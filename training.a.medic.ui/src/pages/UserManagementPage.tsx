import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import {
  type CreateUserRequest,
  type UpdateUserRequest,
  type UserResponse,
  type UserRole,
  createUser,
  deactivateUser,
  getUsers,
  updateUser,
} from '../api/users';
import { useAuth } from '../context/AuthContext';

const ROLES: UserRole[] = ['SuperAdmin', 'Admin', 'Student'];
const PAGE_SIZE = 10;

type ModalMode = 'create' | 'edit';

interface ModalState {
  mode: ModalMode;
  user?: UserResponse;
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

export function UserManagementPage() {
  const { logout } = useAuth();

  const [users, setUsers] = useState<UserResponse[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [searchInput, setSearchInput] = useState('');
  const [activeSearch, setActiveSearch] = useState('');
  const [loading, setLoading] = useState(false);
  const [listError, setListError] = useState<string | null>(null);

  const [modal, setModal] = useState<ModalState | null>(null);
  const [formFullName, setFormFullName] = useState('');
  const [formEmail, setFormEmail] = useState('');
  const [formPassword, setFormPassword] = useState('');
  const [formRole, setFormRole] = useState<UserRole>('Student');
  const [formError, setFormError] = useState<string | null>(null);
  const [formSubmitting, setFormSubmitting] = useState(false);

  const totalPages = Math.max(1, Math.ceil(totalCount / PAGE_SIZE));

  const load = (p: number, search: string) => {
    setLoading(true);
    setListError(null);
    getUsers(p, PAGE_SIZE, search)
      .then((data) => {
        setUsers(data.items);
        setTotalCount(data.totalCount);
      })
      .catch((err: unknown) =>
        setListError(err instanceof Error ? err.message : 'Failed to load users.'),
      )
      .finally(() => setLoading(false));
  };

  useEffect(() => {
    load(page, activeSearch);
  }, [page, activeSearch]);

  const openCreate = () => {
    setModal({ mode: 'create' });
    setFormFullName('');
    setFormEmail('');
    setFormPassword('');
    setFormRole('Student');
    setFormError(null);
  };

  const openEdit = (user: UserResponse) => {
    setModal({ mode: 'edit', user });
    setFormFullName(user.fullName ?? '');
    setFormEmail(user.email);
    setFormPassword('');
    setFormRole((user.roles[0] as UserRole) ?? 'Student');
    setFormError(null);
  };

  const closeModal = () => setModal(null);

  const handleDeactivate = (user: UserResponse) => {
    if (!window.confirm(`Deactivate ${user.email}? They will no longer be able to log in.`)) return;
    deactivateUser(user.id)
      .then(() => load(page, activeSearch))
      .catch((err: unknown) =>
        setListError(err instanceof Error ? err.message : 'Failed to deactivate user.'),
      );
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setFormError(null);
    setFormSubmitting(true);
    try {
      if (modal?.mode === 'create') {
        const payload: CreateUserRequest = {
          fullName: formFullName,
          email: formEmail,
          password: formPassword,
          role: formRole,
        };
        await createUser(payload);
      } else if (modal?.mode === 'edit' && modal.user) {
        const payload: UpdateUserRequest = {};
        if (formFullName !== (modal.user.fullName ?? '')) payload.fullName = formFullName;
        if (formEmail !== modal.user.email) payload.email = formEmail;
        if (formRole !== modal.user.roles[0]) payload.role = formRole;
        await updateUser(modal.user.id, payload);
      }
      closeModal();
      load(page, activeSearch);
    } catch (err: unknown) {
      setFormError(err instanceof Error ? err.message : 'An error occurred.');
    } finally {
      setFormSubmitting(false);
    }
  };

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    setPage(1);
    setActiveSearch(searchInput);
  };

  return (
    <div className="page">
      <header className="top-bar">
        <h1>User Management</h1>
        <button type="button" className="link-button" onClick={() => void logout()}>
          Sign out
        </button>
      </header>

      <section className="panel">
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '12px' }}>
          <form onSubmit={handleSearch} style={{ display: 'flex', gap: '8px' }}>
            <input
              type="search"
              placeholder="Search by name or email…"
              value={searchInput}
              onChange={(e) => setSearchInput(e.target.value)}
              style={{ ...inputStyle, width: '240px' }}
            />
            <button type="submit" style={btnStyle('primary')}>Search</button>
            {activeSearch && (
              <button
                type="button"
                style={btnStyle('ghost')}
                onClick={() => { setSearchInput(''); setActiveSearch(''); setPage(1); }}
              >
                Clear
              </button>
            )}
          </form>
          <button type="button" style={btnStyle('primary')} onClick={openCreate}>
            + New User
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
                <th style={{ padding: '8px' }}>Email</th>
                <th style={{ padding: '8px' }}>Roles</th>
                <th style={{ padding: '8px' }}>Status</th>
                <th style={{ padding: '8px' }}>Actions</th>
              </tr>
            </thead>
            <tbody>
              {users.length === 0 ? (
                <tr>
                  <td colSpan={5} style={{ padding: '16px', textAlign: 'center', color: '#888' }}>
                    No users found.
                  </td>
                </tr>
              ) : (
                users.map((u) => (
                  <tr key={u.id} style={{ borderBottom: '1px solid #f0f0f0' }}>
                    <td style={{ padding: '8px' }}>{u.fullName ?? '—'}</td>
                    <td style={{ padding: '8px' }}>{u.email}</td>
                    <td style={{ padding: '8px' }}>{u.roles.join(', ') || '—'}</td>
                    <td style={{ padding: '8px' }}>
                      <span
                        style={{
                          padding: '2px 8px',
                          borderRadius: '12px',
                          fontSize: '12px',
                          background: u.status === 'Active' ? '#c6f6d5' : '#fed7d7',
                          color: u.status === 'Active' ? '#276749' : '#9b2c2c',
                        }}
                      >
                        {u.status}
                      </span>
                    </td>
                    <td style={{ padding: '8px', display: 'flex', gap: '6px' }}>
                      <button type="button" style={btnStyle('ghost')} onClick={() => openEdit(u)}>
                        Edit
                      </button>
                      {u.status === 'Active' && (
                        <button
                          type="button"
                          style={btnStyle('danger')}
                          onClick={() => handleDeactivate(u)}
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

      {/* Modal */}
      {modal && (
        <div
          role="dialog"
          aria-modal="true"
          aria-label={modal.mode === 'create' ? 'Create user' : 'Edit user'}
          style={{
            position: 'fixed', inset: 0, background: 'rgba(0,0,0,0.45)',
            display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 100,
          }}
          onClick={(e) => { if (e.target === e.currentTarget) closeModal(); }}
        >
          <div
            style={{
              background: '#fff', borderRadius: '8px', padding: '28px 32px',
              minWidth: '360px', maxWidth: '480px', width: '100%', boxShadow: '0 8px 32px rgba(0,0,0,0.18)',
            }}
          >
            <h2 style={{ marginTop: 0, marginBottom: '20px', fontSize: '18px' }}>
              {modal.mode === 'create' ? 'Create New User' : 'Edit User'}
            </h2>
            <form onSubmit={(e) => void handleSubmit(e)} style={{ display: 'flex', flexDirection: 'column', gap: '14px' }}>
              <div style={fieldStyle}>
                <label htmlFor="um-fullname" style={{ fontSize: '13px', fontWeight: 500 }}>Full Name</label>
                <input
                  id="um-fullname"
                  type="text"
                  required
                  value={formFullName}
                  onChange={(e) => setFormFullName(e.target.value)}
                  style={inputStyle}
                />
              </div>
              <div style={fieldStyle}>
                <label htmlFor="um-email" style={{ fontSize: '13px', fontWeight: 500 }}>Email</label>
                <input
                  id="um-email"
                  type="email"
                  required
                  value={formEmail}
                  onChange={(e) => setFormEmail(e.target.value)}
                  style={inputStyle}
                />
              </div>
              {modal.mode === 'create' && (
                <div style={fieldStyle}>
                  <label htmlFor="um-password" style={{ fontSize: '13px', fontWeight: 500 }}>Password</label>
                  <input
                    id="um-password"
                    type="password"
                    required
                    value={formPassword}
                    onChange={(e) => setFormPassword(e.target.value)}
                    style={inputStyle}
                    autoComplete="new-password"
                  />
                </div>
              )}
              <div style={fieldStyle}>
                <label htmlFor="um-role" style={{ fontSize: '13px', fontWeight: 500 }}>Role</label>
                <select
                  id="um-role"
                  value={formRole}
                  onChange={(e) => setFormRole(e.target.value as UserRole)}
                  style={{ ...inputStyle, background: '#fff' }}
                >
                  {ROLES.map((r) => (
                    <option key={r} value={r}>{r}</option>
                  ))}
                </select>
              </div>
              {formError && <p className="error" style={{ margin: 0 }}>{formError}</p>}
              <div style={{ display: 'flex', gap: '8px', justifyContent: 'flex-end', marginTop: '4px' }}>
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
    </div>
  );
}
