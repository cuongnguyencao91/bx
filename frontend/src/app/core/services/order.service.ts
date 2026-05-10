import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CartLine } from '../models/cart.model';

export interface CreateOrderResult {
  orderId: string;
  totalAmount: number;
}

@Injectable({ providedIn: 'root' })
export class OrderService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/orders`;

  createFromCart(lines: readonly CartLine[]): Observable<CreateOrderResult> {
    const items = lines.map((l) => ({
      productId: l.productId,
      quantity: l.quantity
    }));
    return this.http.post<CreateOrderResult>(this.url, { items });
  }
}
