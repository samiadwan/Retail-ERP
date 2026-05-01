import { SyncStatus } from './sync-status.enum';

/** Row shape from `GET /api/sync/status` (subset of {@link Sale} plus sync fields). */
export interface SaleSyncStatusRow {
  id: string;
  productName: string;
  totalPrice: number;
  timestamp: string;
  syncStatus: SyncStatus;
  syncAttempts: number;
}
