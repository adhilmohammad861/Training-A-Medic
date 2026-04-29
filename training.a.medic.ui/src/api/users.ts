import { apiRequest } from './http';

export type UserRole = 'SuperAdmin' | 'Admin' | 'Student';

export interface UserResponse {
  id: string;
  fullName: string | null;
  email: string;
  roles: string[];
  status: string;
}

export interface UsersListResponse {
  items: UserResponse[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface CreateUserRequest {
  fullName: string;
  email: string;
  password: string;
  role: UserRole;
}

export interface UpdateUserRequest {
  fullName?: string;
  email?: string;
  role?: UserRole;
}

export async function getUsers(
  page = 1,
  pageSize = 10,
  search = '',
): Promise<UsersListResponse> {
  const params = new URLSearchParams({
    page: String(page),
    pageSize: String(pageSize),
    ...(search ? { search } : {}),
  });
  const res = await apiRequest(`/users?${params.toString()}`);
  if (!res.ok) throw new Error(`Failed to fetch users (${res.status})`);
  return res.json() as Promise<UsersListResponse>;
}

export async function createUser(data: CreateUserRequest): Promise<UserResponse> {
  const res = await apiRequest('/users', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data),
  });
  if (!res.ok) {
    const body = (await res.json().catch(() => ({}))) as { message?: string };
    throw new Error(body.message ?? `Failed to create user (${res.status})`);
  }
  return res.json() as Promise<UserResponse>;
}

export async function updateUser(id: string, data: UpdateUserRequest): Promise<UserResponse> {
  const res = await apiRequest(`/users/${id}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data),
  });
  if (!res.ok) {
    const body = (await res.json().catch(() => ({}))) as { message?: string };
    throw new Error(body.message ?? `Failed to update user (${res.status})`);
  }
  return res.json() as Promise<UserResponse>;
}

export async function deactivateUser(id: string): Promise<void> {
  const res = await apiRequest(`/users/${id}`, { method: 'DELETE' });
  if (!res.ok) {
    const body = (await res.json().catch(() => ({}))) as { message?: string };
    throw new Error(body.message ?? `Failed to deactivate user (${res.status})`);
  }
}
