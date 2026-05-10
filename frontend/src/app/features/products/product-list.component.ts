import { Component, inject, OnInit, signal } from '@angular/core';
import { ProductCardComponent } from '../../shared/components/product-card/product-card.component';
import { CartService } from '../../core/services/cart.service';
import { ProductService } from '../../core/services/product.service';
import { Product } from '../../core/models/product.model';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [ProductCardComponent],
  templateUrl: './product-list.component.html',
  styleUrl: './product-list.component.scss'
})
export class ProductListComponent implements OnInit {
  private readonly productsApi = inject(ProductService);
  private readonly cart = inject(CartService);

  protected readonly products = signal<Product[]>([]);
  protected readonly error = signal<string | null>(null);
  protected readonly loading = signal(true);

  ngOnInit(): void {
    this.productsApi.getAll().subscribe({
      next: (data) => {
        this.products.set(data);
        this.loading.set(false);
        this.error.set(null);
      },
      error: () => {
        this.loading.set(false);
        this.error.set('Không tải được danh sách sản phẩm. Hãy chạy API backend và thử lại.');
      }
    });
  }

  protected onAddToCart(product: Product): void {
    this.cart.addToCart(product);
    window.alert(`Đã thêm sản phẩm "${product.name}" vào giỏ hàng thành công!`);
  }
}
