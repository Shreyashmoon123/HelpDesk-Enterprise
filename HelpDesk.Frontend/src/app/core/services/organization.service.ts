import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AddTeamMemberRequest,
  CreateDepartmentRequest,
  CreateTeamRequest,
  CreateTicketCategoryRequest,
  CreateUserRequest,
  DepartmentResponse,
  PermissionResponse,
  RolePermissionResponse,
  RoleResponse,
  TeamMemberResponse,
  TeamResponse,
  TicketCategoryResponse,
  UpdateTeamRequest,
  UpdateTicketCategoryRequest,
  UserResponse,
  UserRoleResponse,
} from '../../shared/models/organization.models';

@Injectable({ providedIn: 'root' })
export class OrganizationService {
  private readonly http = inject(HttpClient);
  private readonly base = environment.apiUrl;

  // Users
  getUsers(): Observable<UserResponse[]> {
    return this.http.get<UserResponse[]>(`${this.base}/Users`);
  }

  getUserById(id: string): Observable<UserResponse> {
    return this.http.get<UserResponse>(`${this.base}/Users/${id}`);
  }

  createUser(request: CreateUserRequest): Observable<UserResponse> {
    return this.http.post<UserResponse>(`${this.base}/Users`, request);
  }

  // Departments
  getDepartments(): Observable<DepartmentResponse[]> {
    return this.http.get<DepartmentResponse[]>(`${this.base}/Departments`);
  }

  createDepartment(request: CreateDepartmentRequest): Observable<DepartmentResponse> {
    return this.http.post<DepartmentResponse>(`${this.base}/Departments`, request);
  }

  // Teams
  getTeams(): Observable<TeamResponse[]> {
    return this.http.get<TeamResponse[]>(`${this.base}/Teams`);
  }

  getTeamById(id: string): Observable<TeamResponse> {
    return this.http.get<TeamResponse>(`${this.base}/Teams/${id}`);
  }

  createTeam(request: CreateTeamRequest): Observable<TeamResponse> {
    return this.http.post<TeamResponse>(`${this.base}/Teams`, request);
  }

  updateTeam(id: string, request: UpdateTeamRequest): Observable<TeamResponse> {
    return this.http.put<TeamResponse>(`${this.base}/Teams/${id}`, request);
  }

  getTeamMembers(teamId: string): Observable<TeamMemberResponse[]> {
    return this.http.get<TeamMemberResponse[]>(`${this.base}/Teams/${teamId}/members`);
  }

  addTeamMember(teamId: string, request: AddTeamMemberRequest): Observable<TeamMemberResponse> {
    return this.http.post<TeamMemberResponse>(`${this.base}/Teams/${teamId}/members`, request);
  }

  removeTeamMember(teamId: string, userId: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/Teams/${teamId}/members/${userId}`);
  }

  // Ticket Categories
  getCategories(): Observable<TicketCategoryResponse[]> {
    return this.http.get<TicketCategoryResponse[]>(`${this.base}/TicketCategories`);
  }

  createCategory(request: CreateTicketCategoryRequest): Observable<TicketCategoryResponse> {
    return this.http.post<TicketCategoryResponse>(`${this.base}/TicketCategories`, request);
  }

  updateCategory(
    id: string,
    request: UpdateTicketCategoryRequest,
  ): Observable<TicketCategoryResponse> {
    return this.http.put<TicketCategoryResponse>(`${this.base}/TicketCategories/${id}`, request);
  }

  deleteCategory(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/TicketCategories/${id}`);
  }

  // Roles & Permissions
  getRoles(): Observable<RoleResponse[]> {
    return this.http.get<RoleResponse[]>(`${this.base}/Roles`);
  }

  getUserRoles(userId: string): Observable<UserRoleResponse[]> {
    return this.http.get<UserRoleResponse[]>(`${this.base}/Roles/users/${userId}`);
  }

  getRolePermissions(roleId: string): Observable<RolePermissionResponse[]> {
    return this.http.get<RolePermissionResponse[]>(`${this.base}/Roles/${roleId}/permissions`);
  }

  getPermissions(): Observable<PermissionResponse[]> {
    return this.http.get<PermissionResponse[]>(`${this.base}/Permissions`);
  }
}
