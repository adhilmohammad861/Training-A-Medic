import axios from 'axios';
import { authTokenStore } from '../auth/tokenStore';

const examApi = axios.create({
  baseURL: import.meta.env.VITE_EXAM_API_BASE_URL ?? 'http://localhost:5274/api',
});

examApi.interceptors.request.use((config) => {
  const token = authTokenStore.get() ?? import.meta.env.VITE_AUTH_TOKEN ?? 'dev-token';
  config.headers.Authorization = `Bearer ${token}`;
  return config;
});

export interface StudentDto {
  id: string;
  name: string;
  email: string;
}

export interface BatchDto {
  id: string;
  name: string;
}

export interface AssignmentSummaryDto {
  id: string;
  testId: string;
  testTitle: string;
  studentId: string | null;
  studentName: string | null;
  batchId: string | null;
  batchName: string | null;
  startDate: string;
  endDate: string;
  status: string;
  createdAt: string;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}

export const getAssignments = (page = 1, pageSize = 10) =>
  examApi.get<PagedResult<AssignmentSummaryDto>>('/assignments', { params: { page, pageSize } });

// Returns all assignments for the currently logged-in student (resolved by JWT email on the API)
export const getMyAssignments = () =>
  examApi.get<AssignmentSummaryDto[]>('/assignments/my');

export const getAssignment = (id: string) =>
  examApi.get<AssignmentSummaryDto>(`/assignments/${id}`);

export const createAssignment = (data: {
  testId: string;
  studentId: string | null;
  batchId: string | null;
  startDate: string;
  endDate: string;
}) => examApi.post<AssignmentSummaryDto>('/assignments', data);

export const deleteAssignment = (id: string) =>
  examApi.delete(`/assignments/${id}`);

export const getStudents = () =>
  examApi.get<StudentDto[]>('/students');

export const getBatches = () =>
  examApi.get<BatchDto[]>('/batches');

// ── Admin Monitor ──────────────────────────────────────────────────────────

export interface AssignmentMonitorDto {
  id: string;
  testTitle: string;
  studentName: string | null;
  batchName: string | null;
  startDate: string;
  endDate: string;
  status: string;
  violationCount: number;
  submittedAt: string | null;
}

export interface AnswerDto {
  questionId: string;
  questionText: string;
  selectedOption: string;
  timeTakenSeconds: number;
  answeredAt: string;
}

export interface ViolationDto {
  id: string;
  type: string;
  occurredAt: string;
}

export const getMonitorAssignments = (status?: string) =>
  examApi.get<AssignmentMonitorDto[]>('/assignments/monitor', {
    params: status ? { status } : undefined,
  });

export const getAssignmentAnswers = (id: string) =>
  examApi.get<AnswerDto[]>(`/assignments/${id}/answers`);

export const getAssignmentViolations = (id: string) =>
  examApi.get<ViolationDto[]>(`/assignments/${id}/violations`);

// ── Take Test (EXAM-005) ───────────────────────────────────────────────────

export interface TestQuestionDto {
  id: string;
  text: string;
  topic: string;
  optionA: string;
  optionB: string;
  optionC: string;
  optionD: string;
  timerSeconds: number;
}

export interface AssignmentQuestionsDto {
  assignmentId: string;
  testTitle: string;
  endDate: string;
  questions: TestQuestionDto[];
}

export const getAssignmentQuestions = (id: string) =>
  examApi.get<AssignmentQuestionsDto>(`/assignments/${id}/questions`);

export const startAssignment = (id: string) =>
  examApi.post(`/assignments/${id}/start`);

export const recordAnswer = (
  id: string,
  data: { questionId: string; selectedOption: string; timeTakenSeconds: number },
) => examApi.post(`/assignments/${id}/answers`, data);

export const logViolation = (id: string, type: string) =>
  examApi.post(`/assignments/${id}/violations`, { type });

export const completeAssignment = (
  id: string,
  data: {
    answers: { questionId: string; selectedOption: string; timeTakenSeconds: number }[];
    violations: string[];
  },
) => examApi.post(`/assignments/${id}/complete`, data);
