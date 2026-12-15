import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { forkJoin } from 'rxjs';

import { ProductsApi } from '../../core/api/products-api';
import { SearchApi } from '../../core/api/search-api';
import { Product, SearchMode, SearchResponse, SearchResult } from '../../core/models';
import { ProductCard } from '../../shared/product-card';

/** 'Both' runs a semantic AND a keyword search, shown side by side. */
type ModeChoice = SearchMode | 'Both';

@Component({
  selector: 'app-search-page',
  imports: [ProductCard],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './search-page.html',
  styleUrl: './search-page.css',
})
export class SearchPage {
  private readonly searchApi = inject(SearchApi);
  private readonly productsApi = inject(ProductsApi);

  protected readonly modes: { value: ModeChoice; label: string }[] = [
    { value: 'Semantic', label: 'Semantic' },
    { value: 'Keyword', label: 'Keyword' },
    { value: 'Both', label: 'Compare both' },
  ];

  protected readonly examples = [
    'keep my coffee hot',
    'gift for someone who runs marathons',
    'help me sleep better',
    'something for a long flight',
    'rainy day hike',
    'fun evening with the kids',
  ];

  // ---- Form ----
  protected readonly query = signal('');
  protected readonly mode = signal<ModeChoice>('Semantic');
  protected readonly category = signal<string | null>(null);
  protected readonly maxPrice = signal<number | null>(null);
  protected readonly categories = signal<string[]>([]);

  // ---- Results ----
  /** One response for Semantic/Keyword, two for "Compare both". */
  protected readonly responses = signal<SearchResponse[]>([]);
  protected readonly searching = signal(false);
  protected readonly selected = signal<Product | null>(null);
  protected readonly similar = signal<SearchResult[]>([]);

  constructor() {
    this.productsApi.categories().subscribe((list) => this.categories.set(list));
  }

  protected setMaxPrice(value: string): void {
    const number = Number(value);
    this.maxPrice.set(value.trim() === '' || Number.isNaN(number) ? null : number);
  }

  protected useExample(text: string): void {
    this.query.set(text);
    this.search();
  }

  protected setMode(mode: ModeChoice): void {
    this.mode.set(mode);
    if (this.query().trim()) {
      this.search();
    }
  }

  protected search(): void {
    const q = this.query().trim();
    if (!q || this.searching()) {
      return;
    }

    const base = { q, category: this.category(), maxPrice: this.maxPrice() };
    const modes: SearchMode[] = this.mode() === 'Both' ? ['Semantic', 'Keyword'] : [this.mode() as SearchMode];

    this.searching.set(true);
    this.selected.set(null);

    // forkJoin sends the requests at the same time and waits for all of them.
    forkJoin(modes.map((mode) => this.searchApi.search({ ...base, mode }))).subscribe({
      next: (responses) => {
        this.responses.set(responses);
        this.searching.set(false);
      },
      error: () => this.searching.set(false),
    });
  }

  /** Click a product: show products with the closest embeddings to it. */
  protected select(product: Product): void {
    if (this.selected()?.id === product.id) {
      this.selected.set(null);
      return;
    }
    this.selected.set(product);
    this.similar.set([]);
    this.productsApi.similar(product.id).subscribe((list) => this.similar.set(list));
  }
}
