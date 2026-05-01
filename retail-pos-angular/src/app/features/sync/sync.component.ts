import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatChip, MatChipSet } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTableModule } from '@angular/material/table';
import { finalize, switchMap } from 'rxjs';
import { SaleSyncStatusRow } from '../../core/models/sale-sync-status-row.model';
import { SyncStatus } from '../../core/models/sync-status.enum';
import { SyncSalesResult } from '../../core/models/sync-sales-result.model';
import { SyncService } from '../../core/services/sync.service';

@Component({
  selector: 'app-sync',
  imports: [
    DatePipe,
    DecimalPipe,
    MatButtonModule,
    MatCardModule,
    MatChip,
    MatChipSet,
    MatProgressSpinnerModule,
    MatSnackBarModule,
    MatTableModule,
  ],
  templateUrl: './sync.component.html',
  styleUrl: './sync.component.scss',
})
export class SyncComponent implements OnInit {
  private readonly syncApi = inject(SyncService);
  private readonly snack = inject(MatSnackBar);

  readonly statusRows = signal<SaleSyncStatusRow[]>([]);
  readonly loadingTable = signal(false);
  readonly syncing = signal(false);
  readonly lastResult = signal<SyncSalesResult | null>(null);

  readonly displayedColumns: string[] = [
    'productName',
    'totalPrice',
    'timestamp',
    'syncAttempts',
    'status',
  ];

  ngOnInit(): void {
    this.refreshStatus();
  }

  refreshStatus(): void {
    this.loadingTable.set(true);
    this.syncApi
      .getStatus()
      .pipe(finalize(() => this.loadingTable.set(false)))
      .subscribe({
        next: (rows) => this.statusRows.set(rows),
        error: () =>
          this.snack.open('Could not load sync status.', 'Dismiss', {
            duration: 5000,
          }),
      });
  }

  syncToErp(): void {
    if (this.syncing()) {
      return;
    }
    this.syncing.set(true);
    this.syncApi
      .syncSales()
      .pipe(
        switchMap((result) => {
          this.lastResult.set(result);
          return this.syncApi.getStatus();
        }),
        finalize(() => this.syncing.set(false)),
      )
      .subscribe({
        next: (rows) => this.statusRows.set(rows),
        error: () => {
          this.snack.open('Sync request failed.', 'Dismiss', {
            duration: 6000,
          });
        },
      });
  }

  statusChipLabel(status: SyncStatus): string {
    return status;
  }

  statusChipTone(status: SyncStatus): 'pending' | 'synced' | 'failed' {
    switch (status) {
      case SyncStatus.Pending:
        return 'pending';
      case SyncStatus.Synced:
        return 'synced';
      case SyncStatus.Failed:
        return 'failed';
      default:
        return 'pending';
    }
  }

  trackById(_: number, row: SaleSyncStatusRow): string {
    return row.id;
  }
}
