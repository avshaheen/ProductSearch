import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';

import { SearchResult } from '../core/models';
import { formatPrice } from './format';

/** One search result. The bar shows the score: how close in meaning the product is to the search. */
@Component({
  selector: 'app-product-card',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <button type="button" class="card product" [class.selected]="selected()" (click)="picked.emit()">
      <span class="top">
        <span class="badge">{{ result().product.category }}</span>
        <strong class="price">{{ formatPrice(result().product.price) }}</strong>
      </span>
      <span class="name">{{ result().product.name }}</span>
      <span class="brand muted">{{ result().product.brand }}</span>
      <span class="description muted">{{ result().product.description }}</span>

      @if (percent() !== null) {
        <span class="score" [title]="'Score ' + result().score + ' (1 - cosine distance)'">
          <span class="bar"><span class="fill" [style.width.%]="percent()"></span></span>
          <span class="muted">{{ percent() }}% match</span>
        </span>
      }
    </button>
  `,
  styles: `
    .product {
      width: 100%;
      height: 100%;
      display: flex;
      flex-direction: column;
      gap: 0.3rem;
      padding: 0.9rem;
      text-align: left;
      font: inherit;
      color: var(--text);
      cursor: pointer;
    }
    .product:hover {
      border-color: #c9ccf5;
    }
    .product.selected {
      border-color: var(--primary);
      box-shadow: 0 0 0 2px var(--primary-soft);
    }
    .top {
      display: flex;
      justify-content: space-between;
      align-items: center;
      gap: 0.5rem;
    }
    .name {
      font-weight: 600;
      margin-top: 0.2rem;
    }
    .brand {
      font-size: 0.8rem;
    }
    .description {
      font-size: 0.85rem;
      display: -webkit-box;
      -webkit-line-clamp: 3;
      -webkit-box-orient: vertical;
      overflow: hidden;
    }
    .score {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      margin-top: auto;
      padding-top: 0.4rem;
      font-size: 0.75rem;
    }
    .bar {
      flex: 1;
      height: 6px;
      border-radius: 999px;
      background: var(--surface-muted);
      overflow: hidden;
    }
    .fill {
      display: block;
      height: 100%;
      background: var(--primary);
    }
  `,
})
export class ProductCard {
  readonly result = input.required<SearchResult>();
  readonly selected = input(false);
  readonly picked = output<void>();

  protected readonly formatPrice = formatPrice;
  protected readonly percent = computed(() => {
    const score = this.result().score;
    return score === null ? null : Math.round(score * 100);
  });
}
