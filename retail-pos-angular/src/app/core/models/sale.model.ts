import { SyncStatus } from './sync-status.enum';

export interface Sale {
  id: string;
  productId: string;
  productName: string;
  barcode: string;
  quantity: number;
  unitPrice: number;
  totalPrice: number;
  timestamp: string;
  syncStatus: SyncStatus;
  syncAttempts: number;
}

export interface CreateSaleRequest {
  productId: string;
  quantity: number;
  barcode: string;
}
