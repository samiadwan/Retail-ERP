import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../api.config';
import { SaleSyncStatusRow } from '../models/sale-sync-status-row.model';
import { SyncSalesResult } from '../models/sync-sales-result.model';

@Injectable({ providedIn: 'root' })
export class SyncService {
  private readonly http = inject(HttpClient);

  private readonly base = `${API_BASE_URL}/sync`;

  syncSales(): Observable<SyncSalesResult> {
    return this.http.post<SyncSalesResult>(`${this.base}/sync-sales`, {});
  }

  getStatus(): Observable<SaleSyncStatusRow[]> {
    return this.http.get<SaleSyncStatusRow[]>(`${this.base}/status`);
  }
}
