import { DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import {
  Component,
  computed,
  inject,
  OnInit,
  signal,
} from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { finalize } from 'rxjs';
import { Product } from '../../core/models/product.model';
import { ProductService } from '../../core/services/product.service';
import { SaleService } from '../../core/services/sale.service';

function saleErrorMessage(err: unknown, fallback: string): string {
  if (
    err instanceof HttpErrorResponse &&
    err.error &&
    typeof err.error === 'object' &&
    'error' in err.error
  ) {
    const msg = (err.error as { error?: unknown }).error;
    if (typeof msg === 'string' && msg.length > 0) {
      return msg;
    }
  }
  return fallback;
}

@Component({
  selector: 'app-pos',
  imports: [
    DecimalPipe,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressSpinnerModule,
    MatSnackBarModule,
  ],
  templateUrl: './pos.component.html',
  styleUrl: './pos.component.scss',
})
export class PosComponent implements OnInit {
  private readonly productsApi = inject(ProductService);
  private readonly salesApi = inject(SaleService);
  private readonly snack = inject(MatSnackBar);

  readonly products = signal<Product[]>([]);
  readonly barcode = signal('');
  readonly quantity = signal(1);
  /** Product list load / refresh (after sale). */
  readonly loading = signal(false);
  /** Sale POST in flight. */
  readonly submitting = signal(false);

  readonly selectedProduct = computed(() => {
    const code = this.barcode().trim();
    if (!code) {
      return undefined;
    }
    return this.products().find((p) => p.barcode === code);
  });

  readonly totalPrice = computed(() => {
    const p = this.selectedProduct();
    const q = this.quantity();
    if (!p || q < 1) {
      return 0;
    }
    return p.price * q;
  });

  ngOnInit(): void {
    this.loadProducts();
  }

  onBarcodeInput(ev: Event): void {
    const v = (ev.target as HTMLInputElement).value;
    this.barcode.set(v);
  }

  onQuantityInput(ev: Event): void {
    const raw = Number((ev.target as HTMLInputElement).value);
    if (!Number.isFinite(raw) || raw < 1) {
      this.quantity.set(1);
      return;
    }
    this.quantity.set(Math.floor(raw));
  }

  loadProducts(): void {
    this.loading.set(true);
    this.productsApi
      .getAll()
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (rows) => this.products.set(rows),
        error: () =>
          this.snack.open('Could not load products.', 'Dismiss', {
            duration: 5000,
          }),
      });
  }

  submitSale(): void {
    const p = this.selectedProduct();
    const q = this.quantity();
    if (!p || q < 1 || this.loading() || this.submitting()) {
      return;
    }

    this.submitting.set(true);
    this.salesApi
      .create({
        productId: p.id,
        quantity: q,
        barcode: p.barcode,
      })
      .pipe(finalize(() => this.submitting.set(false)))
      .subscribe({
        next: () => {
          this.snack.open(`Sale recorded — ${p.name} × ${q}`, 'OK', {
            duration: 3500,
          });
          this.barcode.set('');
          this.quantity.set(1);
          this.loadProducts();
        },
        error: (err) =>
          this.snack.open(
            saleErrorMessage(err, 'Could not record sale.'),
            'Dismiss',
            { duration: 6000 },
          ),
      });
  }
}
