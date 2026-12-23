import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { catchError, forkJoin, of } from 'rxjs';
import { OperationsService } from '../../core/services/operations.service';
import { OrganizationService } from '../../core/services/organization.service';
import { ToastService } from '../../core/services/toast.service';
import { ConfirmModal } from '../../shared/components/confirm-modal/confirm-modal.component';
import { EmptyState } from '../../shared/components/empty-state/empty-state.component';
import { PageHeader } from '../../shared/components/page-header/page-header.component';
import {
  SystemSettingResponse,
} from '../../shared/models/operations.models';
import {
  PermissionResponse,
  RoleResponse,
  TicketCategoryResponse,
} from '../../shared/models/organization.models';
import { extractErrorMessage, isForbiddenError } from '../../shared/utils/error.util';

@Component({
  selector: 'app-settings',
  standalone: true,
  imports: [DatePipe, ReactiveFormsModule, PageHeader, EmptyState, ConfirmModal],
  templateUrl: './settings.component.html',
  styleUrl: './settings.component.scss',
})
export class Settings implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly operations = inject(OperationsService);
  private readonly orgService = inject(OrganizationService);
  private readonly toastService = inject(ToastService);

  protected readonly tab = signal<'system' | 'categories' | 'roles'>('system');
  protected readonly loading = signal(true);
  protected readonly saving = signal(false);

  protected readonly settings = signal<SystemSettingResponse[]>([]);
  protected readonly settingsForbidden = signal(false);
  protected readonly settingModalOpen = signal(false);
  protected readonly editingSetting = signal<SystemSettingResponse | null>(null);

  protected readonly categories = signal<TicketCategoryResponse[]>([]);
  protected readonly categoriesForbidden = signal(false);
  protected readonly categoryModalOpen = signal(false);
  protected readonly editingCategory = signal<TicketCategoryResponse | null>(null);
  protected readonly categoryToDelete = signal<TicketCategoryResponse | null>(null);

  protected readonly roles = signal<RoleResponse[]>([]);
  protected readonly permissions = signal<PermissionResponse[]>([]);
  protected readonly rolesForbidden = signal(false);

  protected readonly settingForm = this.fb.nonNullable.group({
    key: ['', [Validators.required, Validators.maxLength(100)]],
    value: ['', [Validators.required, Validators.maxLength(2000)]],
    description: ['', [Validators.required, Validators.maxLength(500)]],
  });

  protected readonly categoryForm = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(150)]],
    description: ['', [Validators.maxLength(500)]],
    isActive: [true],
  });

  ngOnInit(): void {
    this.loadAll();
  }

  protected loadAll(): void {
    this.loading.set(true);
    this.settingsForbidden.set(false);
    this.categoriesForbidden.set(false);
    this.rolesForbidden.set(false);

    forkJoin({
      settings: this.operations.getSettings().pipe(
        catchError((err) => {
          if (isForbiddenError(err)) this.settingsForbidden.set(true);
          return of([]);
        }),
      ),
      categories: this.orgService.getCategories().pipe(
        catchError((err) => {
          if (isForbiddenError(err)) this.categoriesForbidden.set(true);
          return of([]);
        }),
      ),
      roles: this.orgService.getRoles().pipe(
        catchError((err) => {
          if (isForbiddenError(err)) this.rolesForbidden.set(true);
          return of([]);
        }),
      ),
      permissions: this.orgService.getPermissions().pipe(catchError(() => of([]))),
    }).subscribe(({ settings, categories, roles, permissions }) => {
      this.settings.set(settings);
      this.categories.set(categories);
      this.roles.set(roles);
      this.permissions.set(permissions);
      this.loading.set(false);
    });
  }

  protected openSettingCreate(): void {
    this.editingSetting.set(null);
    this.settingForm.reset({ key: '', value: '', description: '' });
    this.settingModalOpen.set(true);
  }

  protected openSettingEdit(s: SystemSettingResponse): void {
    this.editingSetting.set(s);
    this.settingForm.reset({ key: s.key, value: s.value, description: s.description });
    this.settingModalOpen.set(true);
  }

  protected submitSetting(): void {
    if (this.settingForm.invalid) {
      this.settingForm.markAllAsTouched();
      return;
    }
    const raw = this.settingForm.getRawValue();
    this.saving.set(true);
    this.operations
      .saveSetting(raw.key.trim(), {
        value: raw.value.trim(),
        description: raw.description.trim(),
      })
      .subscribe({
        next: () => {
          this.saving.set(false);
          this.settingModalOpen.set(false);
          this.toastService.success('System setting saved.');
          this.loadAll();
        },
        error: (err) => {
          this.saving.set(false);
          this.toastService.error(extractErrorMessage(err));
        },
      });
  }

  protected openCategoryCreate(): void {
    this.editingCategory.set(null);
    this.categoryForm.reset({ name: '', description: '', isActive: true });
    this.categoryModalOpen.set(true);
  }

  protected openCategoryEdit(c: TicketCategoryResponse): void {
    this.editingCategory.set(c);
    this.categoryForm.reset({
      name: c.name,
      description: c.description ?? '',
      isActive: c.isActive,
    });
    this.categoryModalOpen.set(true);
  }

  protected submitCategory(): void {
    if (this.categoryForm.invalid) {
      this.categoryForm.markAllAsTouched();
      return;
    }
    const raw = this.categoryForm.getRawValue();
    const editing = this.editingCategory();
    this.saving.set(true);
    const obs = editing
      ? this.orgService.updateCategory(editing.id, {
          name: raw.name.trim(),
          description: raw.description.trim() || null,
          isActive: raw.isActive,
        })
      : this.orgService.createCategory({
          name: raw.name.trim(),
          description: raw.description.trim() || null,
        });

    obs.subscribe({
      next: () => {
        this.saving.set(false);
        this.categoryModalOpen.set(false);
        this.toastService.success(editing ? 'Category updated.' : 'Category created.');
        this.loadAll();
      },
      error: (err) => {
        this.saving.set(false);
        this.toastService.error(extractErrorMessage(err));
      },
    });
  }

  protected confirmDeleteCategory(): void {
    const c = this.categoryToDelete();
    if (!c) return;
    this.saving.set(true);
    this.orgService.deleteCategory(c.id).subscribe({
      next: () => {
        this.saving.set(false);
        this.categoryToDelete.set(null);
        this.toastService.success('Category deleted.');
        this.loadAll();
      },
      error: (err) => {
        this.saving.set(false);
        this.toastService.error(extractErrorMessage(err));
      },
    });
  }
}
