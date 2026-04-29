import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import {
  type BatchResponse,
  type BatchStudentResponse,
  type CreateBatchRequest,
  type UpdateBatchRequest,
  addStudentsToBatch,
  createBatch,
  deactivateBatch,
  getBatchStudents,
  getBatches,
  removeStudentFromBatch,
  updateBatch,
} from '../api/batches';
import { type UserResponse, getUsers } from '../api/users';
import { useAuth } from '../context/AuthContext';

const PAGE_SIZE = 10;

type MainModalMode = 'create' | 'edit';

interface MainModalState {
  mode: MainModalMode;
  batch?: BatchResponse;
}

const fieldStyle: React.CSSProperties = {
  display: 'flex',
  flexDirection: 'column',
  gap: '4px',
};

const inputStyle: React.CSSProperties = {
  padding: '6px 10px',
  border: '1px solid #ccc',
  borderRadius: '4px',
  fontSize: '14px',
};

const btnStyle = (variant: 'primary' | 'danger' | 'ghost'): React.CSSProperties => ({
  padding: '6px 14px',
  border: 'none',
  borderRadius: '4px',
  cursor: 'pointer',
  fontSize: '13px',
  background: variant === 'primary' ? '#0070f3' : variant === 'danger' ? '#e53e3e' : '#eee',
  color: variant === 'ghost' ? '#333' : '#fff',
});

const statusBadge = (status: string): React.CSSProperties => ({
  padding: '2px 8px',
  borderRadius: '12px',
  fontSize: '12px',
  background: status === 'Active' ? '#c6f6d5' : '#fed7d7',
  color: status === 'Active' ? '#276749' : '#9b2c2c',
});

export function BatchManagementPage() {
  const { logout } = useAuth();

  // ── Batch list state ──────────────────────────────────────────────────────
  const [batches, setBatches] = useState<BatchResponse[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [searchInput, setSearchInput] = useState('');
  const [activeSearch, setActiveSearch] = useState('');
  const [loading, setLoading] = useState(false);
  const [listError, setListError] = useState<string | null>(null);

  // ── Create / Edit modal ───────────────────────────────────────────────────
  const [modal, setModal] = useState<MainModalState | null>(null);
  const [formName, setFormName] = useState('');
  const [formTrainingCenter, setFormTrainingCenter] = useState('');
  const [formError, setFormError] = useState<string | null>(null);
  const [formSubmitting, setFormSubmitting] = useState(false);

  // ── Students modal ────────────────────────────────────────────────────────
  const [studentModal, setStudentModal] = useState<BatchResponse | null>(null);
  const [batchStudents, setBatchStudents] = useState<BatchStudentResponse[]>([]);
  const [studentsLoading, setStudentsLoading] = useState(false);
  const [studentsError, setStudentsError] = useState<string | null>(null);
  const [studentSearch, setStudentSearch] = useState('');
  const [searchResults, setSearchResults] = useState<UserResponse[]>([]);
  const [searchLoading, setSearchLoading] = useState(false);
  const [addError, setAddError] = useState<string | null>(null);

  const totalPages = Math.max(1, Math.ceil(totalCount / PAGE_SIZE));

  // ── Load batches ──────────────────────────────────────────────────────────
  const load = (p: number, search: string) => {
    setLoading(true);
    setListError(null);
    getBatches(p, PAGE_SIZE, search)
      .then((data) => {
        setBatches(data.items);
        setTotalCount(data.totalCount);
      })
      .catch((err: unknown) =>
        setListError(err instanceof Error ? err.message : 'Failed to load batches.'),
      )
      .finally(() => setLoading(false));
  };

  useEffect(() => {
    load(page, activeSearch);
  }, [page, activeSearch]);

  // ── Create / Edit handlers ────────────────────────────────────────────────
  const openCreate = () => {
    setModal({ mode: 'create' });
    setFormName('');
    setFormTrainingCenter('');
    setFormError(null);
  };

  const openEdit = (batch: BatchResponse) => {
    setModal({ mode: 'edit', batch });
    setFormName(batch.name);
    setFormTrainingCenter(batch.trainingCenterId);
    setFormError(null);
  };

  const closeModal = () => setModal(null);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setFormError(null);
    setFormSubmitting(true);
    try {
      if (modal?.mode === 'create') {
        const payload: CreateBatchRequest = {
          name: formName,
          trainingCenterId: formTrainingCenter,
        };
        await createBatch(payload);
      } else if (modal?.mode === 'edit' && modal.batch) {
        const payload: UpdateBatchRequest = {};
        if (formName !== modal.batch.name) payload.name = formName;
        await updateBatch(modal.batch.id, payload);
      }
      closeModal();
      load(page, activeSearch);
    } catch (err: unknown) {
      setFormError(err instanceof Error ? err.message : 'An error occurred.');
    } finally {
      setFormSubmitting(false);
    }
  };

  const handleDeactivate = (batch: BatchResponse) => {
    if (!window.confirm(`Deactivate "${batch.name}"? Students will still be listed but test assignments will be restricted.`)) return;
    deactivateBatch(batch.id)
      .then(() => load(page, activeSearch))
      .catch((err: unknown) =>
        setListError(err instanceof Error ? err.message : 'Failed to deactivate batch.'),
      );
  };

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    setPage(1);
    setActiveSearch(searchInput);
  };

  // ── Students modal handlers ───────────────────────────────────────────────
  const openStudents = (batch: BatchResponse) => {
    setStudentModal(batch);
    setStudentSearch('');
    setSearchResults([]);
    setAddError(null);
    setStudentsError(null);
    setStudentsLoading(true);
    getBatchStudents(batch.id)
      .then((data) => setBatchStudents(data.items))
      .catch((err: unknown) =>
        setStudentsError(err instanceof Error ? err.message : 'Failed to load students.'),
      )
      .finally(() => setStudentsLoading(false));
  };

  const closeStudents = () => {
    setStudentModal(null);
    setBatchStudents([]);
    setSearchResults([]);
  };

  const handleStudentSearch = (e: React.FormEvent) => {
    e.preventDefault();
    if (!studentSearch.trim()) return;
    setSearchLoading(true);
    getUsers(1, 20, studentSearch)
      .then((data) => {
        const assignedIds = new Set(batchStudents.map((s) => s.studentId));
        const eligible = data.items.filter(
          (u) =>
            u.roles.some((r) => r.toLowerCase() === 'student') &&
            !assignedIds.has(u.id),
        );
        setSearchResults(eligible);
      })
      .catch(() => setSearchResults([]))
      .finally(() => setSearchLoading(false));
  };

  const handleAddStudent = (user: UserResponse) => {
    if (!studentModal) return;
    setAddError(null);
    addStudentsToBatch(studentModal.id, [user.id])
      .then((data) => {
        setBatchStudents(data.items);
        setSearchResults((prev) => prev.filter((u) => u.id !== user.id));
        // Refresh the batch list so student count updates
        load(page, activeSearch);
      })
      .catch((err: unknown) =>
        setAddError(err instanceof Error ? err.message : 'Failed to add student.'),
      );
  };

  const handleRemoveStudent = (studentId: string) => {
    if (!studentModal) return;
    setAddError(null);
    removeStudentFromBatch(studentModal.id, studentId)
      .then(() => {
        setBatchStudents((prev) => prev.filter((s) => s.studentId !== studentId));
        load(page, activeSearch);
      })
      .catch((err: unknown) =>
        setAddError(err instanceof Error ? err.message : 'Failed to remove student.'),
      );
  };

  // ── Render ────────────────────────────────────────────────────────────────
  return (
    <div className="page">
      <header className="top-bar">
        <h1>Batch Management</h1>
        <button type="button" className="link-button" onClick={() => void logout()}>
          Sign out
        </button>
      </header>

      <section className="panel">
        <div
          style={{
            display: 'flex',
            justifyContent: 'space-between',
            alignItems: 'center',
            marginBottom: '12px',
          }}
        >
          <form onSubmit={handleSearch} style={{ display: 'flex', gap: '8px' }}>
            <input
              type="search"
              placeholder="Search by batch name…"
              value={searchInput}
              onChange={(e) => setSearchInput(e.target.value)}
              style={{ ...inputStyle, width: '240px' }}
            />
            <button type="submit" style={btnStyle('primary')}>
              Search
            </button>
            {activeSearch && (
              <button
                type="button"
                style={btnStyle('ghost')}
                onClick={() => {
                  setSearchInput('');
                  setActiveSearch('');
                  setPage(1);
                }}
              >
                Clear
              </button>
            )}
          </form>
          <button type="button" style={btnStyle('primary')} onClick={openCreate}>
            + New Batch
          </button>
        </div>

        {listError && <p className="error">{listError}</p>}

        {loading ? (
          <p className="muted">Loading…</p>
        ) : (
          <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: '14px' }}>
            <thead>
              <tr style={{ borderBottom: '2px solid #e2e8f0', textAlign: 'left' }}>
                <th style={{ padding: '8px' }}>Name</th>
                <th style={{ padding: '8px' }}>Training Center</th>
                <th style={{ padding: '8px' }}>Status</th>
                <th style={{ padding: '8px' }}>Students</th>
                <th style={{ padding: '8px' }}>Actions</th>
              </tr>
            </thead>
            <tbody>
              {batches.length === 0 ? (
                <tr>
                  <td colSpan={5} style={{ padding: '16px', textAlign: 'center', color: '#888' }}>
                    No batches found.
                  </td>
                </tr>
              ) : (
                batches.map((b) => (
                  <tr key={b.id} style={{ borderBottom: '1px solid #f0f0f0' }}>
                    <td style={{ padding: '8px' }}>{b.name}</td>
                    <td style={{ padding: '8px' }}>{b.trainingCenterId}</td>
                    <td style={{ padding: '8px' }}>
                      <span style={statusBadge(b.status)}>{b.status}</span>
                    </td>
                    <td style={{ padding: '8px' }}>{b.studentCount}</td>
                    <td style={{ padding: '8px', display: 'flex', gap: '6px', flexWrap: 'wrap' }}>
                      <button type="button" style={btnStyle('ghost')} onClick={() => openEdit(b)}>
                        Edit
                      </button>
                      <button
                        type="button"
                        style={btnStyle('ghost')}
                        onClick={() => openStudents(b)}
                      >
                        Students
                      </button>
                      {b.status === 'Active' && (
                        <button
                          type="button"
                          style={btnStyle('danger')}
                          onClick={() => handleDeactivate(b)}
                        >
                          Deactivate
                        </button>
                      )}
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        )}

        {!loading && totalPages > 1 && (
          <div style={{ display: 'flex', gap: '8px', alignItems: 'center', marginTop: '12px' }}>
            <button
              type="button"
              style={btnStyle('ghost')}
              disabled={page === 1}
              onClick={() => setPage((p) => p - 1)}
            >
              ← Prev
            </button>
            <span style={{ fontSize: '13px', color: '#555' }}>
              Page {page} of {totalPages} ({totalCount} total)
            </span>
            <button
              type="button"
              style={btnStyle('ghost')}
              disabled={page === totalPages}
              onClick={() => setPage((p) => p + 1)}
            >
              Next →
            </button>
          </div>
        )}
      </section>

      <nav className="nav-links">
        <Link to="/">← Back to Home</Link>
      </nav>

      {/* ── Create / Edit Modal ─────────────────────────────────────────── */}
      {modal && (
        <div
          role="dialog"
          aria-modal="true"
          aria-label={modal.mode === 'create' ? 'Create batch' : 'Edit batch'}
          style={{
            position: 'fixed',
            inset: 0,
            background: 'rgba(0,0,0,0.45)',
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            zIndex: 100,
          }}
          onClick={(e) => {
            if (e.target === e.currentTarget) closeModal();
          }}
        >
          <div
            style={{
              background: '#fff',
              borderRadius: '8px',
              padding: '28px 32px',
              minWidth: '360px',
              maxWidth: '480px',
              width: '100%',
              boxShadow: '0 8px 32px rgba(0,0,0,0.18)',
            }}
          >
            <h2 style={{ marginTop: 0, marginBottom: '20px', fontSize: '18px' }}>
              {modal.mode === 'create' ? 'Create New Batch' : 'Edit Batch'}
            </h2>
            <form
              onSubmit={(e) => void handleSubmit(e)}
              style={{ display: 'flex', flexDirection: 'column', gap: '14px' }}
            >
              <div style={fieldStyle}>
                <label htmlFor="bm-name" style={{ fontSize: '13px', fontWeight: 500 }}>
                  Batch Name
                </label>
                <input
                  id="bm-name"
                  type="text"
                  required
                  value={formName}
                  onChange={(e) => setFormName(e.target.value)}
                  style={inputStyle}
                />
              </div>
              {modal.mode === 'create' && (
                <div style={fieldStyle}>
                  <label htmlFor="bm-tc" style={{ fontSize: '13px', fontWeight: 500 }}>
                    Training Center
                  </label>
                  <input
                    id="bm-tc"
                    type="text"
                    required
                    placeholder="e.g. TC-001 or Center Name"
                    value={formTrainingCenter}
                    onChange={(e) => setFormTrainingCenter(e.target.value)}
                    style={inputStyle}
                  />
                </div>
              )}
              {formError && (
                <p className="error" style={{ margin: 0 }}>
                  {formError}
                </p>
              )}
              <div
                style={{ display: 'flex', gap: '8px', justifyContent: 'flex-end', marginTop: '4px' }}
              >
                <button type="button" style={btnStyle('ghost')} onClick={closeModal}>
                  Cancel
                </button>
                <button type="submit" style={btnStyle('primary')} disabled={formSubmitting}>
                  {formSubmitting ? 'Saving…' : modal.mode === 'create' ? 'Create' : 'Save'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* ── Students Modal ──────────────────────────────────────────────── */}
      {studentModal && (
        <div
          role="dialog"
          aria-modal="true"
          aria-label="Manage students"
          style={{
            position: 'fixed',
            inset: 0,
            background: 'rgba(0,0,0,0.45)',
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            zIndex: 100,
          }}
          onClick={(e) => {
            if (e.target === e.currentTarget) closeStudents();
          }}
        >
          <div
            style={{
              background: '#fff',
              borderRadius: '8px',
              padding: '28px 32px',
              minWidth: '480px',
              maxWidth: '640px',
              width: '100%',
              maxHeight: '80vh',
              overflowY: 'auto',
              boxShadow: '0 8px 32px rgba(0,0,0,0.18)',
            }}
          >
            <div
              style={{
                display: 'flex',
                justifyContent: 'space-between',
                alignItems: 'center',
                marginBottom: '16px',
              }}
            >
              <h2 style={{ margin: 0, fontSize: '18px' }}>
                Students — {studentModal.name}
              </h2>
              <button type="button" style={btnStyle('ghost')} onClick={closeStudents}>
                Close
              </button>
            </div>

            {addError && (
              <p className="error" style={{ marginBottom: '12px' }}>
                {addError}
              </p>
            )}

            {/* Current students */}
            <h3 style={{ fontSize: '14px', fontWeight: 600, marginBottom: '8px', marginTop: 0 }}>
              Current Students ({batchStudents.length})
            </h3>
            {studentsLoading ? (
              <p className="muted">Loading…</p>
            ) : studentsError ? (
              <p className="error">{studentsError}</p>
            ) : batchStudents.length === 0 ? (
              <p className="muted" style={{ marginBottom: '16px' }}>
                No students assigned yet.
              </p>
            ) : (
              <table
                style={{
                  width: '100%',
                  borderCollapse: 'collapse',
                  fontSize: '13px',
                  marginBottom: '20px',
                }}
              >
                <thead>
                  <tr style={{ borderBottom: '2px solid #e2e8f0', textAlign: 'left' }}>
                    <th style={{ padding: '6px 8px' }}>Name</th>
                    <th style={{ padding: '6px 8px' }}>Email</th>
                    <th style={{ padding: '6px 8px' }}>Status</th>
                    <th style={{ padding: '6px 8px' }}></th>
                  </tr>
                </thead>
                <tbody>
                  {batchStudents.map((s) => (
                    <tr key={s.studentId} style={{ borderBottom: '1px solid #f0f0f0' }}>
                      <td style={{ padding: '6px 8px' }}>{s.fullName ?? '—'}</td>
                      <td style={{ padding: '6px 8px' }}>{s.email}</td>
                      <td style={{ padding: '6px 8px' }}>
                        <span style={statusBadge(s.status)}>{s.status}</span>
                      </td>
                      <td style={{ padding: '6px 8px' }}>
                        <button
                          type="button"
                          style={btnStyle('danger')}
                          onClick={() => handleRemoveStudent(s.studentId)}
                        >
                          Remove
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}

            {/* Add students */}
            <h3 style={{ fontSize: '14px', fontWeight: 600, marginBottom: '8px', marginTop: 0 }}>
              Add Students
            </h3>
            <form
              onSubmit={(e) => void handleStudentSearch(e)}
              style={{ display: 'flex', gap: '8px', marginBottom: '12px' }}
            >
              <input
                type="search"
                placeholder="Search by name or email…"
                value={studentSearch}
                onChange={(e) => setStudentSearch(e.target.value)}
                style={{ ...inputStyle, flex: 1 }}
              />
              <button type="submit" style={btnStyle('primary')} disabled={searchLoading}>
                {searchLoading ? 'Searching…' : 'Search'}
              </button>
            </form>

            {searchResults.length > 0 && (
              <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: '13px' }}>
                <thead>
                  <tr style={{ borderBottom: '2px solid #e2e8f0', textAlign: 'left' }}>
                    <th style={{ padding: '6px 8px' }}>Name</th>
                    <th style={{ padding: '6px 8px' }}>Email</th>
                    <th style={{ padding: '6px 8px' }}></th>
                  </tr>
                </thead>
                <tbody>
                  {searchResults.map((u) => (
                    <tr key={u.id} style={{ borderBottom: '1px solid #f0f0f0' }}>
                      <td style={{ padding: '6px 8px' }}>{u.fullName ?? '—'}</td>
                      <td style={{ padding: '6px 8px' }}>{u.email}</td>
                      <td style={{ padding: '6px 8px' }}>
                        <button
                          type="button"
                          style={btnStyle('primary')}
                          onClick={() => handleAddStudent(u)}
                        >
                          Add
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}

            {searchResults.length === 0 && studentSearch && !searchLoading && (
              <p className="muted">No eligible students found.</p>
            )}
          </div>
        </div>
      )}
    </div>
  );
}
