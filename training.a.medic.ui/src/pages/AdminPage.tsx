import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  getTests,
  getTestById,
  deleteTest,
  updateTest,
  type TestSummaryDto,
} from '../api/examTests';
import '../exam.css';

const PAGE_SIZE = 10;

export function AdminPage() {
  const navigate = useNavigate();

  const [tests, setTests] = useState<TestSummaryDto[]>([]);
  const [page, setPage] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [publishingId, setPublishingId] = useState<string | null>(null);
  const [deletingId, setDeletingId] = useState<string | null>(null);

  const totalPages = Math.max(1, Math.ceil(totalCount / PAGE_SIZE));

  const load = async (p: number) => {
    setLoading(true);
    setError(null);
    try {
      const res = await getTests(p, PAGE_SIZE);
      setTests(res.data.items);
      setTotalCount(res.data.totalCount);
    } catch {
      setError('Could not load tests. Make sure the Exam API is running on port 5274.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { void load(page); }, [page]);

  const handlePublish = async (test: TestSummaryDto) => {
    if (test.status === 'Published') return;
    setActionError(null);
    setPublishingId(test.id);
    try {
      // Fetch the full test to preserve existing question order
      const detail = await getTestById(test.id);
      const questionIds = detail.data.questions.map((q) => q.id);
      await updateTest(test.id, {
        title: test.title,
        description: test.description,
        status: 'Published',
        questionIds,
      });
      await load(page);
    } catch {
      setActionError(`Failed to publish "${test.title}". Please try again.`);
    } finally {
      setPublishingId(null);
    }
  };

  const handleDelete = async (test: TestSummaryDto) => {
    if (!window.confirm(`Delete test "${test.title}"? This cannot be undone.`)) return;
    setActionError(null);
    setDeletingId(test.id);
    try {
      await deleteTest(test.id);
      // If we just deleted the last item on this page, step back
      const remaining = tests.length - 1;
      if (remaining === 0 && page > 1) {
        setPage((p) => p - 1);
      } else {
        await load(page);
      }
    } catch {
      setActionError(`Failed to delete "${test.title}". Please try again.`);
    } finally {
      setDeletingId(null);
    }
  };

  const draftCount = tests.filter((t) => t.status === 'Draft').length;
  const publishedCount = tests.filter((t) => t.status === 'Published').length;

  return (
    <div className="exam-page">
      {/* ── Header ── */}
      <div className="admin-header">
        <h1>Tests</h1>
        <button
          className="exam-btn primary"
          onClick={() => navigate('/exam/tests/new')}
        >
          + Create Test
        </button>
      </div>

      {/* ── Stats ── */}
      {!loading && !error && (
        <div className="admin-stats">
          <div className="admin-stat-card">
            <span className="admin-stat-value">{totalCount}</span>
            <span className="admin-stat-label">Total Tests</span>
          </div>
          <div className="admin-stat-card">
            <span className="admin-stat-value published">{publishedCount}</span>
            <span className="admin-stat-label">Published</span>
          </div>
          <div className="admin-stat-card">
            <span className="admin-stat-value draft">{draftCount}</span>
            <span className="admin-stat-label">Drafts</span>
          </div>
        </div>
      )}

      {/* ── Error banners ── */}
      {error && <p className="exam-status-msg error">{error}</p>}
      {actionError && (
        <div className="exam-status-msg error admin-action-error">
          {actionError}
          <button className="admin-dismiss" onClick={() => setActionError(null)}>✕</button>
        </div>
      )}

      {/* ── Content ── */}
      {loading && <p className="exam-status-msg">Loading tests…</p>}

      {!loading && !error && tests.length === 0 && (
        <div className="admin-empty">
          <p>No tests yet.</p>
          <button
            className="exam-btn primary"
            onClick={() => navigate('/exam/tests/new')}
          >
            Create your first test
          </button>
        </div>
      )}

      {!loading && tests.length > 0 && (
        <>
          <table className="exam-tests-table">
            <thead>
              <tr>
                <th>Title</th>
                <th>Questions</th>
                <th>Status</th>
                <th>Created</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {tests.map((test) => {
                const isPublishing = publishingId === test.id;
                const isDeleting = deletingId === test.id;
                const busy = isPublishing || isDeleting;
                return (
                  <tr key={test.id} className={busy ? 'admin-row-busy' : ''}>
                    <td>
                      <span className="admin-test-title">{test.title}</span>
                      {test.description && (
                        <span className="admin-test-desc">{test.description}</span>
                      )}
                    </td>
                    <td>{test.questionCount}</td>
                    <td>
                      <span className={`exam-badge ${test.status.toLowerCase()}`}>
                        {test.status}
                      </span>
                    </td>
                    <td>{new Date(test.createdAt).toLocaleDateString()}</td>
                    <td className="actions">
                      <button
                        className="exam-btn sm"
                        disabled={busy}
                        onClick={() => navigate(`/exam/tests/${test.id}/edit`)}
                      >
                        Edit
                      </button>
                      {test.status === 'Draft' && (
                        <button
                          className="exam-btn sm primary"
                          disabled={busy || test.questionCount === 0}
                          title={test.questionCount === 0 ? 'Add questions before publishing' : 'Publish this test'}
                          onClick={() => void handlePublish(test)}
                        >
                          {isPublishing ? '…' : 'Publish'}
                        </button>
                      )}
                      <button
                        className="exam-btn sm danger"
                        disabled={busy}
                        onClick={() => void handleDelete(test)}
                      >
                        {isDeleting ? '…' : 'Delete'}
                      </button>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>

          {totalPages > 1 && (
            <div className="exam-pagination">
              <button disabled={page === 1} onClick={() => setPage(page - 1)}>
                ← Prev
              </button>
              <span>Page {page} of {totalPages}</span>
              <button disabled={page === totalPages} onClick={() => setPage(page + 1)}>
                Next →
              </button>
            </div>
          )}
        </>
      )}
    </div>
  );
}

