import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { catchError, forkJoin, of } from 'rxjs';
import { OrganizationService } from '../../core/services/organization.service';
import { ToastService } from '../../core/services/toast.service';
import { ConfirmModal } from '../../shared/components/confirm-modal/confirm-modal.component';
import { EmptyState } from '../../shared/components/empty-state/empty-state.component';
import { PageHeader } from '../../shared/components/page-header/page-header.component';
import {
  DepartmentResponse,
  TeamMemberResponse,
  TeamResponse,
  UserResponse,
} from '../../shared/models/organization.models';
import { extractErrorMessage, isForbiddenError } from '../../shared/utils/error.util';

@Component({
  selector: 'app-teams',
  standalone: true,
  imports: [DatePipe, FormsModule, ReactiveFormsModule, PageHeader, EmptyState, ConfirmModal],
  templateUrl: './teams.component.html',
  styleUrl: './teams.component.scss',
})
export class Teams implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly orgService = inject(OrganizationService);
  private readonly toastService = inject(ToastService);

  protected readonly loading = signal(true);
  protected readonly forbidden = signal(false);
  protected readonly saving = signal(false);
  protected readonly formOpen = signal(false);
  protected readonly editingTeam = signal<TeamResponse | null>(null);

  protected readonly teams = signal<TeamResponse[]>([]);
  protected readonly departments = signal<DepartmentResponse[]>([]);
  protected readonly users = signal<UserResponse[]>([]);

  protected readonly selectedTeam = signal<TeamResponse | null>(null);
  protected readonly members = signal<TeamMemberResponse[]>([]);
  protected readonly loadingMembers = signal(false);
  protected newMemberUserId = '';
  protected newMemberIsLead = false;
  protected readonly addingMember = signal(false);
  protected readonly memberToRemove = signal<TeamMemberResponse | null>(null);
  protected readonly removingMember = signal(false);

  protected readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(150)]],
    description: ['', [Validators.maxLength(500)]],
    departmentId: [''],
    isActive: [true],
  });

  ngOnInit(): void {
    this.loadData();
  }

  protected loadData(): void {
    this.loading.set(true);
    this.forbidden.set(false);
    forkJoin({
      teams: this.orgService.getTeams().pipe(
        catchError((err) => {
          if (isForbiddenError(err)) this.forbidden.set(true);
          return of([]);
        }),
      ),
      departments: this.orgService.getDepartments().pipe(catchError(() => of([]))),
      users: this.orgService.getUsers().pipe(catchError(() => of([]))),
    }).subscribe(({ teams, departments, users }) => {
      this.teams.set(teams);
      this.departments.set(departments);
      this.users.set(users);
      this.loading.set(false);
    });
  }

  protected openCreate(): void {
    this.editingTeam.set(null);
    this.form.reset({
      name: '',
      description: '',
      departmentId: this.departments()[0]?.id ?? '',
      isActive: true,
    });
    this.formOpen.set(true);
  }

  protected openEdit(team: TeamResponse): void {
    this.editingTeam.set(team);
    this.form.reset({
      name: team.name,
      description: team.description ?? '',
      departmentId: team.departmentId,
      isActive: team.isActive,
    });
    this.formOpen.set(true);
  }

  protected submitTeam(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const raw = this.form.getRawValue();
    const editing = this.editingTeam();
    this.saving.set(true);

    if (editing) {
      this.orgService
        .updateTeam(editing.id, {
          name: raw.name.trim(),
          description: raw.description.trim() || null,
          isActive: raw.isActive,
        })
        .subscribe({
          next: (updated) => {
            this.saving.set(false);
            this.formOpen.set(false);
            this.teams.update((list) => list.map((t) => (t.id === updated.id ? updated : t)));
            this.toastService.success('Team updated.');
          },
          error: (err) => {
            this.saving.set(false);
            this.toastService.error(extractErrorMessage(err));
          },
        });
    } else {
      if (!raw.departmentId) {
        this.saving.set(false);
        this.toastService.warning('Please select a department.');
        return;
      }
      this.orgService
        .createTeam({
          name: raw.name.trim(),
          description: raw.description.trim() || null,
          departmentId: raw.departmentId,
        })
        .subscribe({
          next: (created) => {
            this.saving.set(false);
            this.formOpen.set(false);
            this.teams.update((list) => [...list, created]);
            this.toastService.success(`Team "${created.name}" created.`);
          },
          error: (err) => {
            this.saving.set(false);
            this.toastService.error(extractErrorMessage(err));
          },
        });
    }
  }

  protected openMembers(team: TeamResponse): void {
    this.selectedTeam.set(team);
    this.newMemberUserId = '';
    this.newMemberIsLead = false;
    this.loadingMembers.set(true);
    this.orgService.getTeamMembers(team.id).subscribe({
      next: (list) => {
        this.members.set(list);
        this.loadingMembers.set(false);
      },
      error: (err) => {
        this.loadingMembers.set(false);
        this.toastService.error(extractErrorMessage(err));
      },
    });
  }

  protected addMember(): void {
    const team = this.selectedTeam();
    if (!team || !this.newMemberUserId) return;

    this.addingMember.set(true);
    this.orgService
      .addTeamMember(team.id, { userId: this.newMemberUserId, isTeamLead: this.newMemberIsLead })
      .subscribe({
        next: () => {
          this.addingMember.set(false);
          this.newMemberUserId = '';
          this.newMemberIsLead = false;
          this.toastService.success('Member added to team.');
          this.openMembers(team);
          this.loadData();
        },
        error: (err) => {
          this.addingMember.set(false);
          this.toastService.error(extractErrorMessage(err));
        },
      });
  }

  protected confirmRemoveMember(member: TeamMemberResponse): void {
    this.memberToRemove.set(member);
  }

  protected removeMember(): void {
    const team = this.selectedTeam();
    const member = this.memberToRemove();
    if (!team || !member) return;

    this.removingMember.set(true);
    this.orgService.removeTeamMember(team.id, member.userId).subscribe({
      next: () => {
        this.removingMember.set(false);
        this.memberToRemove.set(null);
        this.members.update((list) => list.filter((m) => m.id !== member.id));
        this.toastService.success('Member removed.');
        this.loadData();
      },
      error: (err) => {
        this.removingMember.set(false);
        this.toastService.error(extractErrorMessage(err));
      },
    });
  }
}
