import { Component } from '@angular/core';
import { AppBannerComponent } from '../../shared/components/app-banner/app-banner.component';
import { ProductListComponent } from '../products/product-list.component';

@Component({
  selector: 'app-home-page',
  standalone: true,
  imports: [AppBannerComponent, ProductListComponent],
  templateUrl: './home-page.component.html',
  styleUrl: './home-page.component.scss'
})
export class HomePageComponent {}
