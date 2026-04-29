import { authTokenStore } from '../auth/tokenStore';

const examBase = import.meta.env.VITE_EXAM_API_BASE_URL ?? 'http://localhost:5274/api';

async function examRequest(path: string, init: RequestInit = {}): Promise<Response> {
  const headers = new Headers(init.headers);
  const token = authTokenStore.get();
  if (token) headers.set('Authorization', `Bearer ${token}`);
  headers.set('Content-Type', 'application/json');
  return fetch(`${examBase}${path}`, { ...init, headers });
}

export interface BatchResponse {
  id: string;
  name: string;
  trainingCenterId: string;
  status: string;
  studentCount: number;
}

export interface BatchesListResponse {
  items: BatchResponse[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface CreateBatchRequest {
  name: string;
  trainingCenterId: string;
}

export interface UpdateBatchRequest {
  name?: string;
}

export interface BatchStudentResponse {
  studentId: string;
  fullName: string | null;
  email: string;
  status: string;
}

export interface BatchStudentsListResponse {
  items: BatchStudentResponse[];
}

export async function getBatches(
  page = 1,
  pageSize = 10,
  search = '',
): Promise<BatchesListResponse> {
  const res = await examRequest('/batches');
  if (!res.ok) throw new Error(`Failed to fetch batches (${res.status})`);
  const items = (await res.json()) as Array<{ id: string; name: string }>;
  // Exam API returns a flat array; adapt to paginated shape expected by the UI
  const filtered = search
    ? items.filter((b) => b.name.toLowerCase().includes(search.toLowerCase()))
    : items;
  const start = (page - 1) * pageSize;
  const pageItems = filtered.slice(start, start + pageSize).map((b) => ({
    id: b.id,
    name: b.name,
    trainingCenterId: '',
    status: 'Active',
    studentCount: 0,
  }));
  return { items: pageItems, totalCount: filtered.length, page, pageSize };
}

export async function createBatch(data: CreateBatchRequest): Promise<BatchResponse> {
  const res = await examRequest('/batches', {
    method: 'POST',
    body: JSON.stringify(data),
  });
  if (!res.ok) {
    const body = (await res.json().catch(() => ({}))) as { message?: string };
    throw new Error(body.message ?? `Failed to create batch (${res.status})`);
  }
  return res.json() as Promise<BatchResponse>;
}

export async function updateBatch(id: string, data: UpdateBatchRequest): Promise<BatchResponse> {
  const res = await examRequest(`/batches/${id}`, {
    method: 'PUT',
    body: JSON.stringify(data),
  });
  if (!res.ok) {
    const body = (await res.json().catch(() => ({}))) as { message?: string };
    throw new Error(body.message ?? `Failed to update batch (${res.status})`);
  }
  return res.json() as Promise<BatchResponse>;
}

export async function deactivateBatch(id: string): Promise<void> {
  const res = await examRequest(`/batches/${id}`, { method: 'DELETE' });
  if (!res.ok) {
    const body = (await res.json().catch(() => ({}))) as { message?: string };
    throw new Error(body.message ?? `Failed to deactivate batch (${res.status})`);
  }
}

export async function getBatchStudents(batchId: string): Promise<BatchStudentsListResponse> {
  const res = await examRequest(`/batches/${batchId}/students`);
  if (!res.ok) throw new Error(`Failed to fetch students (${res.status})`);
  return res.json() as Promise<BatchStudentsListResponse>;
}

export async function addStudentsToBatch(
  batchId: string,
  studentIds: string[],
): Promise<BatchStudentsListResponse> {
  const res = await examRequest(`/batches/${batchId}/students`, {
    method: 'POST',
    body: JSON.stringify({ studentIds }),
  });
  if (!res.ok) {
    const body = (await res.json().catch(() => ({}))) as { message?: string };
    throw new Error(body.message ?? `Failed to add students (${res.status})`);
  }
  return res.json() as Promise<BatchStudentsListResponse>;
}

export async function removeStudentFromBatch(
  batchId: string,
  studentId: string,
): Promise<void> {
  const res = await examRequest(`/batches/${batchId}/students/${studentId}`, {
    method: 'DELETE',
  });
  if (!res.ok) {
    const body = (await res.json().catch(() => ({}))) as { message?: string };
    throw new Error(body.message ?? `Failed to remove student (${res.status})`);
  }
}
