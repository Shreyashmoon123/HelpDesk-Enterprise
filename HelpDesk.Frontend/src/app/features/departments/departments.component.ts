import { DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { OrganizationService } from '../../core/services/organization.service';
import { ToastService } from '../../core/services/toast.service';
import { EmptyState } from '../../shared/components/empty-state/empty-state.component';
import { PageHeader } from '../../shared/components/page-header/page-header.component';
import { DepartmentResponse } from '../../shared/models/organization.models';
import { extractErrorMessage } from '../../shared/utils/error.util';

@Component({
  selector: 'app-departments',
  standalone: true,
  imports: [DatePipe, FormsModule, ReactiveFormsModule, PageHeader, EmptyState],
  templateUrl: './departments.component.html',
  styleUrl: './departments.component.scss',
})
export class Departments implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly orgService = inject(OrganizationService);
  private readonly toastService = inject(ToastService);

  protected readonly loading = signal(true);
  protected readonly saving = signal(false);
  protected readonly createOpen = signal(false);
  protected readonly search = signal('');
  protected readonly departments = signal<DepartmentResponse[]>([]);

  protected readonly filteredDepartments = computed(() => {
    const q = this.search().trim().toLowerCase();
    if (!q) return this.departments();
    return this.departments().filter(
      (d) => d.name.toLowerCase().includes(q) || (d.description ?? '').toLowerCase().includes(q),
    );
  });

  protected readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(150)]],
    description: ['', [Validators.maxLength(500)]],
  });

  ngOnInit(): void {
    this.loadData();
  }

  protected loadData(): void {
    this.loading.set(true);
    this.orgService.getDepartments().subscribe({
      next: (list) => {
        this.departments.set(list);
        this.loading.set(false);
      },
      error: (err) => {
        this.loading.set(false);
        this.toastService.error(extractErrorMessage(err));
      },
    });
  }

  protected openCreate(): void {
    this.form.reset({ name: '', description: '' });
    this.createOpen.set(true);
  }

  protected submitCreate(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const raw = this.form.getRawValue();
    this.saving.set(true);
    this.orgService
      .createDepartment({
        name: raw.name.trim(),
        description: raw.description.trim() || null,
      })
      .subscribe({
        next: (created) => {
          this.saving.set(false);
          this.createOpen.set(false);
          this.departments.update((list) => [...list, created]);
          this.toastService.success(`Department "${created.name}" created.`);
        },
        error: (err) => {
          this.saving.set(false);
          this.toastService.error(extractErrorMessage(err));
        },
      });
  }
}
