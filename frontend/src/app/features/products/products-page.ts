import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';

import { ProductsApi } from '../../core/api/products-api';
import { Product, SaveProduct } from '../../core/models';
import { NotificationService } from '../../core/notifications/notification.service';
import { formatPrice } from '../../shared/format';

const EMPTY_FORM: SaveProduct = { name: '', category: '', brand: '', description: '', price: 0 };

/** The catalog: add, edit and delete products. Saving a product makes its embedding. */
@Component({
  selector: 'app-products-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './products-page.html',
  styleUrl: './products-page.css',
})
export class ProductsPage {
  private readonly api = inject(ProductsApi);
  private readonly notifications = inject(NotificationService);

  protected readonly products = signal<Product[]>([]);
  protected readonly loading = signal(true);
  /** null = the form is closed, 'new' = adding, otherwise the id being edited. */
  protected readonly editingId = signal<string | null>(null);
  protected readonly form = signal<SaveProduct>({ ...EMPTY_FORM });
  protected readonly saving = signal(false);
  protected readonly addingSamples = signal(false);

  protected readonly canSave = computed(() => {
    const f = this.form();
    return (
      f.name.trim().length >= 2 &&
      f.category.trim().length >= 2 &&
      f.brand.trim().length >= 1 &&
      f.description.trim().length >= 10 &&
      f.price >= 0 &&
      !this.saving()
    );
  });
  protected readonly formatPrice = formatPrice;

  constructor() {
    this.load();
  }

  protected add(): void {
    this.form.set({ ...EMPTY_FORM });
    this.editingId.set('new');
  }

  protected edit(product: Product): void {
    const { name, category, brand, description, price } = product;
    this.form.set({ name, category, brand, description, price });
    this.editingId.set(product.id);
  }

  protected cancel(): void {
    this.editingId.set(null);
  }

  protected setField(field: keyof SaveProduct, event: Event): void {
    const raw = (event.target as HTMLInputElement | HTMLTextAreaElement).value;
    const value = field === 'price' ? Number(raw) || 0 : raw;
    this.form.update((f) => ({ ...f, [field]: value }));
  }

  protected save(): void {
    const id = this.editingId();
    if (!id || !this.canSave()) {
      return;
    }
    this.saving.set(true);

    const request = id === 'new' ? this.api.create(this.form()) : this.api.update(id, this.form());
    request.subscribe({
      next: (saved) => {
        this.notifications.success(`"${saved.name}" saved.`);
        this.saving.set(false);
        this.editingId.set(null);
        this.load();
      },
      error: () => this.saving.set(false),
    });
  }

  protected remove(product: Product): void {
    if (!confirm(`Delete "${product.name}"?`)) {
      return;
    }
    this.api.delete(product.id).subscribe(() => {
      this.products.update((list) => list.filter((p) => p.id !== product.id));
      if (this.editingId() === product.id) {
        this.editingId.set(null);
      }
    });
  }

  protected addSamples(): void {
    this.addingSamples.set(true);
    this.api.addSamples().subscribe({
      next: (result) => {
        this.notifications.success(result.added > 0 ? `Added ${result.added} sample products.` : 'The sample products are already there.');
        this.addingSamples.set(false);
        this.load();
      },
      error: () => this.addingSamples.set(false),
    });
  }

  private load(): void {
    this.api.list().subscribe({
      next: (list) => {
        this.products.set(list);
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }
}
