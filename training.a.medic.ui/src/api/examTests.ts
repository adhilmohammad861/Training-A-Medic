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

export interface QuestionDto {
  id: string;
  text: string;
  topic: string;
  optionA: string;
  optionB: string;
  optionC: string;
  optionD: string;
  timerSeconds: number;
}

export interface TestSummaryDto {
  id: string;
  title: string;
  description: string;
  status: string;
  questionCount: number;
  createdAt: string;
  updatedAt: string;
}

export interface TestDetailDto extends Omit<TestSummaryDto, 'questionCount'> {
  questions: QuestionDto[];
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}

export const getTests = (page = 1, pageSize = 10) =>
  examApi.get<PagedResult<TestSummaryDto>>('/tests', { params: { page, pageSize } });

export const getTestById = (id: string) =>
  examApi.get<TestDetailDto>(`/tests/${id}`);

export const createTest = (data: { title: string; description: string; questionIds: string[] }) =>
  examApi.post<TestDetailDto>('/tests', data);

export const updateTest = (id: string, data: { title: string; description: string; status: string; questionIds: string[] }) =>
  examApi.put<TestDetailDto>(`/tests/${id}`, data);

export const deleteTest = (id: string) =>
  examApi.delete(`/tests/${id}`);

export const getQuestions = () =>
  examApi.get<QuestionDto[]>('/questions');

// ── Question Bank (EXAM-007) ──────────────────────────────────────────────

export interface QuestionBankDto {
  id: string;
  text: string;
  topic: string;
  optionA: string;
  optionB: string;
  optionC: string;
  optionD: string;
  correctAnswer: string;
  timerSeconds: number;
}

export const getQuestionBank = (params: {
  page?: number;
  pageSize?: number;
  topic?: string;
  search?: string;
}) => examApi.get<PagedResult<QuestionBankDto>>('/questions', { params });

export const getQuestionTopics = () =>
  examApi.get<string[]>('/questions/topics');

export const getQuestionById = (id: string) =>
  examApi.get<QuestionBankDto>(`/questions/${id}`);
