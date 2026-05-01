import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../api.config';
import { CreateSaleRequest, Sale } from '../models/sale.model';

@Injectable({ providedIn: 'root' })
export class SaleService {
  private readonly http = inject(HttpClient);

  private readonly url = `${API_BASE_URL}/sales`;

  getAll(): Observable<Sale[]> {
    return this.http.get<Sale[]>(this.url);
  }

  create(body: CreateSaleRequest): Observable<Sale> {
    return this.http.post<Sale>(this.url, body);
  }
}
