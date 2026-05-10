import { Injectable, signal, computed } from '@angular/core';
import { CartLine } from '../models/cart.model';
import { Product } from '../models/product.model';

const STORAGE_KEY = 'bluetech-cart';

@Injectable({ providedIn: 'root' })
export class CartService {
  private readonly lines = signal<CartLine[]>(this.readFromStorage());

  readonly cartLines = this.lines.asReadonly();
  readonly totalQuantity = computed(() =>
    this.lines().reduce((sum, l) => sum + l.quantity, 0)
  );
  readonly totalAmount = computed(() =>
    this.lines().reduce((sum, l) => sum + l.price * l.quantity, 0)
  );

  addToCart(product: Product, quantity = 1): void {
    const current = [...this.lines()];
    const idx = current.findIndex((l) => l.productId === product.id);
    if (idx >= 0) {
      current[idx] = {
        ...current[idx],
        quantity: current[idx].quantity + quantity
      };
    } else {
      current.push({
        productId: product.id,
        name: product.name,
        price: product.price,
        imageUrl: product.imageUrl,
        quantity
      });
    }
    this.lines.set(current);
    this.persist();
  }

  clear(): void {
    this.lines.set([]);
    this.persist();
  }

  private readFromStorage(): CartLine[] {
    try {
      const raw = localStorage.getItem(STORAGE_KEY);
      if (!raw) return [];
      const parsed = JSON.parse(raw) as CartLine[];
      return Array.isArray(parsed) ? parsed : [];
    } catch {
      return [];
    }
  }

  private persist(): void {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(this.lines()));
  }
}
