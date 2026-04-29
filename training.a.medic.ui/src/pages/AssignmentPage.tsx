import { useEffect, useState } from 'react';
import {
  getAssignments,
  createAssignment,
  deleteAssignment,
  getStudents,
  getBatches,
  type AssignmentSummaryDto,
  type StudentDto,
  type BatchDto,
} from '../api/examAssignments';
import { getTests, type TestSummaryDto } from '../api/examTests';
import '../exam.css';

interface AssignForm {
  testId: string;
  assignTo: 'student' | 'batch';
  studentId: string;
  batchId: string;
  startDate: string;
  endDate: string;
}

const PAGE_SIZE = 10;

export function AssignmentPage() {

  const [assignments, setAssignments] = useState<AssignmentSummaryDto[]>([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);

  const [tests, setTests] = useState<TestSummaryDto[]>([]);
  const [students, setStudents] = useState<StudentDto[]>([]);
  const [batches, setBatches] = useState<BatchDto[]>([]);

  const [form, setForm] = useState<AssignForm>({
    testId: '', assignTo: 'student', studentId: '', batchId: '', startDate: '', endDate: '',
  });

  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  useEffect(() => { loadDropdowns(); }, []);
  useEffect(() => { loadAssignments(); }, [page]);

  async function loadDropdowns() {
    try {
      const [testsRes, studentsRes, batchesRes] = await Promise.all([
        getTests(1, 100),
        getStudents(),
        getBatches(),
      ]);
      setTests(testsRes.data.items.filter((t) => t.status === 'Published'));
      setStudents(studentsRes.data);
      setBatches(batchesRes.data);
    } catch {
      setError('Failed to load dropdown data.');
    }
  }

  async function loadAssignments() {
    try {
      const res = await getAssignments(page, PAGE_SIZE);
      setAssignments(res.data.items);
      setTotal(res.data.totalCount);
    } catch {
      setError('Failed to load assignments.');
    }
  }

  function handleChange(e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) {
    setForm((f) => ({ ...f, [e.target.name]: e.target.value }));
  }

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setError('');
    setSuccess('');

    if (!form.testId || !form.startDate || !form.endDate) {
      setError('Please fill in all required fields.');
      return;
    }
    if (new Date(form.endDate) <= new Date(form.startDate)) {
      setError('End date must be after the start date.');
      return;
    }
    if (form.assignTo === 'student' && !form.studentId) {
      setError('Please select a student.');
      return;
    }
    if (form.assignTo === 'batch' && !form.batchId) {
      setError('Please select a batch.');
      return;
    }

    setSaving(true);
    try {
      const payload = {
        testId: form.testId,
        studentId: form.assignTo === 'student' ? form.studentId : null,
        batchId: form.assignTo === 'batch' ? form.batchId : null,
        startDate: new Date(form.startDate).toISOString(),
        endDate: new Date(form.endDate).toISOString(),
      };
      await createAssignment(payload);
      setSuccess('Assignment created successfully.');
      setForm({ testId: '', assignTo: 'student', studentId: '', batchId: '', startDate: '', endDate: '' });
      setPage(1);
      await loadAssignments();
    } catch (err: unknown) {
      const axiosErr = err as { response?: { data?: { error?: string } } };
      setError(axiosErr.response?.data?.error ?? 'Failed to create assignment.');
    } finally {
      setSaving(false);
    }
  }

  async function handleDelete(id: string) {
    if (!window.confirm('Delete this assignment?')) return;
    try {
      await deleteAssignment(id);
      await loadAssignments();
    } catch {
      setError('Failed to delete assignment.');
    }
  }

  const totalPages = Math.max(1, Math.ceil(total / PAGE_SIZE));

  return (
    <div className="exam-page">
      {/* ── Header ── */}
      <div className="admin-header">
        <h1>Assignments</h1>
      </div>

      {/* Create form */}
      <section className="exam-card">
        <h2>Assign a Test</h2>

        {error   && <p className="exam-alert error">{error}</p>}
        {success && <p className="exam-alert success">{success}</p>}

        <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
          <div className="exam-form-group">
            <label htmlFor="testId">Published Test *</label>
            <select id="testId" name="testId" value={form.testId} onChange={handleChange} required>
              <option value="">— select a test —</option>
              {tests.map((t) => <option key={t.id} value={t.id}>{t.title}</option>)}
            </select>
          </div>

          <div className="exam-form-group">
            <label>Assign to</label>
            <div className="exam-radio-group">
              <label>
                <input type="radio" name="assignTo" value="student"
                  checked={form.assignTo === 'student'} onChange={handleChange} />
                Student
              </label>
              <label>
                <input type="radio" name="assignTo" value="batch"
                  checked={form.assignTo === 'batch'} onChange={handleChange} />
                Batch
              </label>
            </div>
          </div>

          {form.assignTo === 'student' && (
            <div className="exam-form-group">
              <label htmlFor="studentId">Student *</label>
              <select id="studentId" name="studentId" value={form.studentId} onChange={handleChange}>
                <option value="">— select a student —</option>
                {students.map((s) => <option key={s.id} value={s.id}>{s.name} ({s.email})</option>)}
              </select>
            </div>
          )}

          {form.assignTo === 'batch' && (
            <div className="exam-form-group">
              <label htmlFor="batchId">Batch *</label>
              <select id="batchId" name="batchId" value={form.batchId} onChange={handleChange}>
                <option value="">— select a batch —</option>
                {batches.map((b) => <option key={b.id} value={b.id}>{b.name}</option>)}
              </select>
            </div>
          )}

          <div className="exam-form-group-row">
            <div className="exam-form-group">
              <label htmlFor="startDate">Start Date *</label>
              <input type="datetime-local" id="startDate" name="startDate"
                className="exam-form-input" value={form.startDate} onChange={handleChange} required />
            </div>
            <div className="exam-form-group">
              <label htmlFor="endDate">End Date *</label>
              <input type="datetime-local" id="endDate" name="endDate"
                className="exam-form-input" value={form.endDate} onChange={handleChange} required />
            </div>
          </div>

          <div style={{ display: 'flex', justifyContent: 'flex-end' }}>
            <button type="submit" className="exam-btn primary" disabled={saving}>
              {saving ? 'Assigning...' : 'Assign Test'}
            </button>
          </div>
        </form>
      </section>

      {/* Assignment list */}
      <section className="exam-card">
        <h2>Assignments</h2>
        {assignments.length === 0 ? (
          <p className="exam-status-msg">No assignments yet.</p>
        ) : (
          <>
            <table className="exam-tests-table">
              <thead>
                <tr>
                  <th>Test</th>
                  <th>Assigned To</th>
                  <th>Start</th>
                  <th>End</th>
                  <th>Status</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                {assignments.map((a) => (
                  <tr key={a.id}>
                    <td>{a.testTitle}</td>
                    <td>{a.studentName ?? a.batchName ?? '—'}</td>
                    <td>{new Date(a.startDate).toLocaleDateString()}</td>
                    <td>{new Date(a.endDate).toLocaleDateString()}</td>
                    <td><span className={`exam-badge ${a.status.toLowerCase()}`}>{a.status}</span></td>
                    <td className="actions">
                      <button className="exam-btn sm danger" onClick={() => handleDelete(a.id)}>Delete</button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
            {totalPages > 1 && (
              <div className="exam-pagination">
                <button disabled={page === 1} onClick={() => setPage(page - 1)}>← Prev</button>
                <span>Page {page} of {totalPages}</span>
                <button disabled={page === totalPages} onClick={() => setPage(page + 1)}>Next →</button>
              </div>
            )}
          </>
        )}
      </section>
    </div>
  );
}
