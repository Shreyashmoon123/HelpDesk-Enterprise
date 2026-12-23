export interface UserResponse {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  isActive: boolean;
  departmentId: string | null;
  createdAt: string;
}

export interface CreateUserRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  departmentId: string;
}

export interface DepartmentResponse {
  id: string;
  name: string;
  description: string | null;
  isActive: boolean;
  createdAt: string;
}

export interface CreateDepartmentRequest {
  name: string;
  description?: string | null;
}

export interface TeamResponse {
  id: string;
  name: string;
  description: string | null;
  isActive: boolean;
  departmentId: string;
  departmentName: string;
  memberCount: number;
  createdAt: string;
}

export interface CreateTeamRequest {
  name: string;
  description?: string | null;
  departmentId: string;
}

export interface UpdateTeamRequest {
  name: string;
  description?: string | null;
  isActive: boolean;
}

export interface TeamMemberResponse {
  id: string;
  teamId: string;
  userId: string;
  fullName: string;
  email: string;
  isTeamLead: boolean;
  joinedAt: string;
}

export interface AddTeamMemberRequest {
  userId: string;
  isTeamLead: boolean;
}

export interface TicketCategoryResponse {
  id: string;
  name: string;
  description: string | null;
  isActive: boolean;
  createdAt: string;
}

export interface CreateTicketCategoryRequest {
  name: string;
  description?: string | null;
}

export interface UpdateTicketCategoryRequest {
  name: string;
  description?: string | null;
  isActive: boolean;
}

export interface RoleResponse {
  id: string;
  name: string;
  description: string | null;
  isSystemRole: boolean;
  isActive: boolean;
  createdAt: string;
}

export interface UserRoleResponse {
  userId: string;
  roleId: string;
  roleName: string;
  assignedAt: string;
}

export interface PermissionResponse {
  id: string;
  name: string;
  module: string;
  description: string | null;
}

export interface RolePermissionResponse {
  roleId: string;
  permissionId: string;
  permissionName: string;
  module: string;
}
