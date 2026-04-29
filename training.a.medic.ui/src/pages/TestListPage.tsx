import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { getTests, deleteTest, type TestSummaryDto } from '../api/examTests';
import { useAuth } from '../context/AuthContext';
import '../exam.css';

export function TestListPage() {
  const navigate = useNavigate();
  const { user } = useAuth();
  const isAdmin = user?.roles.some((r) =>
    ['admin', 'superadmin'].includes(r.toLowerCase()),
  );
  const [tests, setTests] = useState<TestSummaryDto[]>([]);
  const [page, setPage] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const pageSize = 10;

  const fetchTests = async () => {
    setLoading(true);
    setError(null);
    try {
      const res = await getTests(page, pageSize);
      setTests(res.data.items);
      setTotalCount(res.data.totalCount);
    } catch {
      setError('Failed to load tests. Make sure the exam API is running.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { fetchTests(); }, [page]);

  const handleDelete = async (id: string, title: string) => {
    if (!window.confirm(`Delete "${title}"?`)) return;
    try {
      await deleteTest(id);
      fetchTests();
    } catch {
      alert('Failed to delete test.');
    }
  };

  const totalPages = Math.ceil(totalCount / pageSize);

  return (
    <div className="exam-page">
      <div className="exam-page-header">
        <h1>{isAdmin ? 'Exam Tests' : 'My Tests'}</h1>
        {isAdmin && (
          <button className="exam-btn primary" onClick={() => navigate('/exam/tests/new')}>
            + Create Test
          </button>
        )}
      </div>

      {loading && <p className="exam-status-msg">Loading...</p>}
      {error && <p className="exam-status-msg error">{error}</p>}

      {!loading && !error && tests.length === 0 && (
        <p className="exam-status-msg">
          {isAdmin ? 'No tests yet. Create your first one!' : 'No tests have been assigned to you yet.'}
        </p>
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
                {isAdmin && <th>Actions</th>}
              </tr>
            </thead>
            <tbody>
              {tests.map((test) => (
                <tr key={test.id}>
                  <td>{test.title}</td>
                  <td>{test.questionCount}</td>
                  <td>
                    <span className={`exam-badge ${test.status.toLowerCase()}`}>
                      {test.status}
                    </span>
                  </td>
                  <td>{new Date(test.createdAt).toLocaleDateString()}</td>
                  {isAdmin && (
                    <td className="actions">
                      <button
                        className="exam-btn sm"
                        onClick={() => navigate(`/exam/tests/${test.id}/edit`)}
                      >
                        Edit
                      </button>
                      <button
                        className="exam-btn sm danger"
                        onClick={() => handleDelete(test.id, test.title)}
                      >
                        Delete
                      </button>
                    </td>
                  )}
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
    </div>
  );
}
