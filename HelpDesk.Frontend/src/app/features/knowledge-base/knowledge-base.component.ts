import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../core/services/auth.service';
import { OperationsService } from '../../core/services/operations.service';
import { ToastService } from '../../core/services/toast.service';
import { ConfirmModal } from '../../shared/components/confirm-modal/confirm-modal.component';
import { EmptyState } from '../../shared/components/empty-state/empty-state.component';
import { PageHeader } from '../../shared/components/page-header/page-header.component';
import { KnowledgeArticleResponse } from '../../shared/models/operations.models';
import { extractErrorMessage, isForbiddenError } from '../../shared/utils/error.util';

@Component({
  selector: 'app-knowledge-base',
  standalone: true,
  imports: [DatePipe, FormsModule, ReactiveFormsModule, PageHeader, EmptyState, ConfirmModal],
  templateUrl: './knowledge-base.component.html',
  styleUrl: './knowledge-base.component.scss',
})
export class KnowledgeBase implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly operations = inject(OperationsService);
  private readonly authService = inject(AuthService);
  private readonly toastService = inject(ToastService);

  protected readonly tab = signal<'published' | 'mine'>('published');
  protected readonly loading = signal(true);
  protected readonly forbidden = signal(false);
  protected readonly saving = signal(false);
  protected readonly modalOpen = signal(false);
  protected readonly viewing = signal<KnowledgeArticleResponse | null>(null);
  protected readonly editing = signal<KnowledgeArticleResponse | null>(null);
  protected readonly toDelete = signal<KnowledgeArticleResponse | null>(null);
  protected readonly deleting = signal(false);
  protected readonly articles = signal<KnowledgeArticleResponse[]>([]);

  protected searchTerm = '';
  protected categoryFilter = '';

  protected readonly form = this.fb.nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(200)]],
    category: ['', [Validators.required, Validators.maxLength(100)]],
    tags: ['', [Validators.maxLength(500)]],
    summary: ['', [Validators.required, Validators.maxLength(500)]],
    content: ['', [Validators.required, Validators.maxLength(20000)]],
  });

  ngOnInit(): void {
    this.loadArticles();
  }

  protected switchTab(next: 'published' | 'mine'): void {
    this.tab.set(next);
    this.loadArticles();
  }

  protected loadArticles(): void {
    this.loading.set(true);
    this.forbidden.set(false);
    const obs =
      this.tab() === 'published'
        ? this.operations.getPublishedArticles(this.searchTerm, this.categoryFilter)
        : this.operations.getMyArticles();

    obs.subscribe({
      next: (list) => {
        this.articles.set(list);
        this.loading.set(false);
      },
      error: (err) => {
        this.loading.set(false);
        if (isForbiddenError(err)) {
          this.forbidden.set(true);
        } else {
          this.toastService.error(extractErrorMessage(err));
        }
      },
    });
  }

  protected openCreate(): void {
    this.editing.set(null);
    this.form.reset({ title: '', category: '', tags: '', summary: '', content: '' });
    this.modalOpen.set(true);
  }

  protected openEdit(article: KnowledgeArticleResponse): void {
    this.editing.set(article);
    this.form.reset({
      title: article.title,
      category: article.category,
      tags: article.tags ?? '',
      summary: article.summary,
      content: article.content,
    });
    this.modalOpen.set(true);
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const raw = this.form.getRawValue();
    const editing = this.editing();
    const payload = {
      title: raw.title.trim(),
      category: raw.category.trim(),
      tags: raw.tags.trim() || null,
      summary: raw.summary.trim(),
      content: raw.content.trim(),
    };

    this.saving.set(true);
    const obs = editing
      ? this.operations.updateArticle(editing.id, payload)
      : this.operations.createArticle(payload);

    obs.subscribe({
      next: () => {
        this.saving.set(false);
        this.modalOpen.set(false);
        this.toastService.success(editing ? 'Article updated.' : 'Draft article created.');
        if (!editing) this.tab.set('mine');
        this.loadArticles();
      },
      error: (err) => {
        this.saving.set(false);
        this.toastService.error(extractErrorMessage(err));
      },
    });
  }

  protected publish(article: KnowledgeArticleResponse): void {
    this.operations.publishArticle(article.id).subscribe({
      next: (res) => {
        this.toastService.success(res.message);
        this.loadArticles();
      },
      error: (err) => this.toastService.error(extractErrorMessage(err)),
    });
  }

  protected confirmDelete(): void {
    const a = this.toDelete();
    if (!a) return;
    this.deleting.set(true);
    this.operations.deleteArticle(a.id).subscribe({
      next: () => {
        this.deleting.set(false);
        this.toDelete.set(null);
        this.articles.update((list) => list.filter((x) => x.id !== a.id));
        this.toastService.success('Article deleted.');
      },
      error: (err) => {
        this.deleting.set(false);
        this.toastService.error(extractErrorMessage(err));
      },
    });
  }

  protected isAuthor(article: KnowledgeArticleResponse): boolean {
    return article.authorId === this.authService.currentUserId();
  }

  protected splitTags(tags: string): string[] {
    return tags
      .split(',')
      .map((t) => t.trim())
      .filter(Boolean);
  }
}
