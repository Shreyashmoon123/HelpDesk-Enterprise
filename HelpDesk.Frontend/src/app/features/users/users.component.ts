import { DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { catchError, forkJoin, of } from 'rxjs';
import { OrganizationService } from '../../core/services/organization.service';
import { ToastService } from '../../core/services/toast.service';
import { EmptyState } from '../../shared/components/empty-state/empty-state.component';
import { PageHeader } from '../../shared/components/page-header/page-header.component';
import { Pagination } from '../../shared/components/pagination/pagination.component';
import {
  DepartmentResponse,
  UserResponse,
  UserRoleResponse,
} from '../../shared/models/organization.models';
import { extractErrorMessage, isForbiddenError } from '../../shared/utils/error.util';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [DatePipe, FormsModule, ReactiveFormsModule, PageHeader, EmptyState, Pagination],
  templateUrl: './users.component.html',
  styleUrl: './users.component.scss',
})
export class Users implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly orgService = inject(OrganizationService);
  private readonly toastService = inject(ToastService);

  protected readonly loading = signal(true);
  protected readonly saving = signal(false);
  protected readonly createOpen = signal(false);

  protected readonly users = signal<UserResponse[]>([]);
  protected readonly departments = signal<DepartmentResponse[]>([]);
  protected readonly search = signal('');
  protected readonly departmentFilter = signal('');
  protected readonly page = signal(1);
  protected readonly pageSize = 10;

  protected readonly selectedUser = signal<UserResponse | null>(null);
  protected readonly selectedUserRoles = signal<UserRoleResponse[]>([]);
  protected readonly loadingRoles = signal(false);
  protected readonly rolesForbidden = signal(false);

  protected readonly filteredUsers = computed(() => {
    const q = this.search().trim().toLowerCase();
    const dep = this.departmentFilter();
    return this.users().filter((u) => {
      if (q) {
        const full = `${u.firstName} ${u.lastName}`.toLowerCase();
        if (!full.includes(q) && !u.email.toLowerCase().includes(q)) return false;
      }
      if (dep && u.departmentId !== dep) return false;
      return true;
    });
  });

  protected readonly pagedUsers = computed(() => {
    const start = (this.page() - 1) * this.pageSize;
    return this.filteredUsers().slice(start, start + this.pageSize);
  });

  protected readonly form = this.fb.nonNullable.group({
    firstName: ['', [Validators.required]],
    lastName: ['', [Validators.required]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]],
    departmentId: ['', [Validators.required]],
  });

  ngOnInit(): void {
    this.loadData();
  }

  protected loadData(): void {
    this.loading.set(true);
    forkJoin({
      users: this.orgService.getUsers().pipe(catchError(() => of([]))),
      departments: this.orgService.getDepartments().pipe(catchError(() => of([]))),
    }).subscribe(({ users, departments }) => {
      this.users.set(users);
      this.departments.set(departments);
      this.loading.set(false);
    });
  }

  protected openCreate(): void {
    this.form.reset({
      firstName: '',
      lastName: '',
      email: '',
      password: '',
      departmentId: this.departments()[0]?.id ?? '',
    });
    this.createOpen.set(true);
  }

  protected submitCreate(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.toastService.warning('Please complete all required fields (password min 8 chars).');
      return;
    }
    this.saving.set(true);
    this.orgService.createUser(this.form.getRawValue()).subscribe({
      next: (created) => {
        this.saving.set(false);
        this.createOpen.set(false);
        this.users.update((list) => [...list, created]);
        this.toastService.success(`User ${created.firstName} ${created.lastName} created.`);
      },
      error: (err) => {
        this.saving.set(false);
        this.toastService.error(extractErrorMessage(err));
      },
    });
  }

  protected viewUser(user: UserResponse): void {
    this.selectedUser.set(user);
    this.selectedUserRoles.set([]);
    this.rolesForbidden.set(false);
    this.loadingRoles.set(true);

    this.orgService.getUserRoles(user.id).subscribe({
      next: (roles) => {
        this.selectedUserRoles.set(roles);
        this.loadingRoles.set(false);
      },
      error: (err) => {
        if (isForbiddenError(err)) this.rolesForbidden.set(true);
        this.loadingRoles.set(false);
      },
    });
  }

  protected departmentName(id: string | null): string {
    if (!id) return '—';
    return this.departments().find((d) => d.id === id)?.name ?? '—';
  }

  protected initials(u: UserResponse): string {
    return `${u.firstName[0] ?? ''}${u.lastName[0] ?? ''}`.toUpperCase();
  }
}
