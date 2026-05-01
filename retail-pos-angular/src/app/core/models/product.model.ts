export interface Product {
  id: string;
  name: string;
  barcode: string;
  price: number;
  stockQuantity: number;
  createdAt: string;
}

export interface CreateProductRequest {
  name: string;
  barcode: string;
  price: number;
  stockQuantity: number;
}
