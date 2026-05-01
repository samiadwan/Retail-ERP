import { DecimalPipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatChip, MatChipSet } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTableModule } from '@angular/material/table';
import { finalize } from 'rxjs';
import { Product } from '../../core/models/product.model';
import { ProductService } from '../../core/services/product.service';

export type StockChipTone = 'out' | 'low' | 'ok';

@Component({
  selector: 'app-inventory',
  imports: [
    DecimalPipe,
    MatCardModule,
    MatChip,
    MatChipSet,
    MatProgressSpinnerModule,
    MatSnackBarModule,
    MatTableModule,
  ],
  templateUrl: './inventory.component.html',
  styleUrl: './inventory.component.scss',
})
export class InventoryComponent implements OnInit {
  private readonly productsApi = inject(ProductService);
  private readonly snack = inject(MatSnackBar);

  readonly products = signal<Product[]>([]);
  readonly loading = signal(false);

  readonly displayedColumns: string[] = [
    'name',
    'barcode',
    'price',
    'stock',
    'status',
  ];

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.loading.set(true);
    this.productsApi
      .getAll()
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (rows) => this.products.set(rows),
        error: () =>
          this.snack.open('Could not load inventory.', 'Dismiss', {
            duration: 5000,
          }),
      });
  }

  stockStatus(stock: number): 'Out' | 'Low' | 'In stock' {
    if (stock <= 0) {
      return 'Out';
    }
    if (stock <= 5) {
      return 'Low';
    }
    return 'In stock';
  }

  /** Maps to chip color: out = red, low = yellow/amber, ok = green. */
  stockColor(stock: number): StockChipTone {
    if (stock <= 0) {
      return 'out';
    }
    if (stock <= 5) {
      return 'low';
    }
    return 'ok';
  }

  trackById(_: number, row: Product): string {
    return row.id;
  }
}
