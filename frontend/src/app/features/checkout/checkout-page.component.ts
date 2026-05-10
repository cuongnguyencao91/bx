import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CartService } from '../../core/services/cart.service';
import { OrderService } from '../../core/services/order.service';

@Component({
  selector: 'app-checkout-page',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './checkout-page.component.html',
  styleUrl: './checkout-page.component.scss'
})
export class CheckoutPageComponent {
  private readonly cart = inject(CartService);
  private readonly orders = inject(OrderService);

  protected readonly lines = this.cart.cartLines;
  protected readonly total = this.cart.totalAmount;
  protected submitting = false;

  formatVnd(value: number): string {
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(value);
  }

  protected confirmOrder(): void {
    const snapshot = this.lines();
    if (!snapshot.length || this.submitting) return;

    this.submitting = true;
    this.orders.createFromCart(snapshot).subscribe({
      next: (res) => {
        this.submitting = false;
        this.cart.clear();
        window.alert(`Đơn hàng đã được ghi nhận.\nMã đơn: ${res.orderId}\nTổng thanh toán: ${this.formatVnd(res.totalAmount)}`);
      },
      error: () => {
        this.submitting = false;
        window.alert('Không gửi được đơn hàng. Kiểm tra API và thử lại.');
      }
    });
  }
}
