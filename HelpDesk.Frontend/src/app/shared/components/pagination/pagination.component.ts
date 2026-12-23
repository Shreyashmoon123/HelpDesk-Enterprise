import { Component, computed, input, output } from '@angular/core';

@Component({
  selector: 'app-pagination',
  standalone: true,
  templateUrl: './pagination.component.html',
  styleUrl: './pagination.component.scss',
})
export class Pagination {
  readonly totalItems = input.required<number>();
  readonly pageSize = input<number>(10);
  readonly page = input<number>(1);
  readonly pageChange = output<number>();

  protected readonly totalPages = computed(() =>
    Math.max(1, Math.ceil(this.totalItems() / this.pageSize())),
  );

  protected readonly startItem = computed(() =>
    this.totalItems() === 0 ? 0 : (this.page() - 1) * this.pageSize() + 1,
  );

  protected readonly endItem = computed(() =>
    Math.min(this.totalItems(), this.page() * this.pageSize()),
  );

  protected readonly visiblePages = computed(() => {
    const total = this.totalPages();
    const current = this.page();
    const start = Math.max(1, current - 2);
    const end = Math.min(total, start + 4);
    const pages: number[] = [];
    for (let i = Math.max(1, end - 4); i <= end; i++) {
      pages.push(i);
    }
    return pages;
  });

  protected goTo(next: number): void {
    if (next < 1 || next > this.totalPages() || next === this.page()) return;
    this.pageChange.emit(next);
  }
}
