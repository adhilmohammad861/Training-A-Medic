import { type ReactNode } from 'react';
import { Navigate, Route, Routes, useLocation, useNavigate } from 'react-router-dom';
import { useAuth } from './context/AuthContext';
import { RequireAuth } from './components/RequireAuth';
import { RequireRole } from './components/RequireRole';
import { AdminPage } from './pages/AdminPage';
import { BatchManagementPage } from './pages/BatchManagementPage';
import { HomePage } from './pages/HomePage';
import { LoginPage } from './pages/LoginPage';
import { UserManagementPage } from './pages/UserManagementPage';
import { TestReportPage } from './pages/TestReportPage';
import { TestListPage } from './pages/TestListPage';
import { TestBuilderPage } from './pages/TestBuilderPage';
import { AssignmentPage } from './pages/AssignmentPage';
import { StudentDashboardPage } from './pages/StudentDashboardPage';
import { AdminMonitorPage } from './pages/AdminMonitorPage';
import { TakeTestPage } from './pages/TakeTestPage';
import { QuestionBankPage } from './pages/QuestionBankPage';
import './shell.css';

// ── Persistent top navbar ─────────────────────────────────────────────────
function AppShell({ children }: { children: ReactNode }) {
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  const isAdmin = user?.roles.some((r) =>
    ['admin', 'superadmin'].includes(r.toLowerCase()),
  );
  const isStudent = !isAdmin; // everyone who isn't admin sees the student shell
  const initial = (user?.email?.[0] ?? '?').toUpperCase();
  const home = isAdmin ? '/admin' : '/exam';

  const testsActive =
    location.pathname === '/admin' || location.pathname.startsWith('/exam/tests');
  const assignmentsActive = location.pathname.startsWith('/exam/assignments');
  const monitorActive = location.pathname.startsWith('/exam/monitor');
  const questionsActive = location.pathname.startsWith('/exam/questions');

  return (
    <div className="shell">
      <nav className="shell-nav">
        {/* Brand → home */}
        <button className="shell-brand" onClick={() => navigate(home)}>
          <span className="shell-logo">🏥</span>
          <span className="shell-brand-text">Training.A.Medic</span>
        </button>

        {/* Nav tabs */}
        {isAdmin && (
          <div className="shell-tabs">
            <button
              className={`shell-tab${testsActive ? ' active' : ''}`}
              onClick={() => navigate('/admin')}
            >
              Tests
            </button>
            <button
              className={`shell-tab${assignmentsActive ? ' active' : ''}`}
              onClick={() => navigate('/exam/assignments')}
            >
              Assignments
            </button>
            <button
              className={`shell-tab${monitorActive ? ' active' : ''}`}
              onClick={() => navigate('/exam/monitor')}
            >
              Monitor
            </button>
            <button
              className={`shell-tab${questionsActive ? ' active' : ''}`}
              onClick={() => navigate('/exam/questions')}
            >
              Question Bank
            </button>
          </div>
        )}
        {isStudent && (
          <div className="shell-tabs">
            <button
              className={`shell-tab${location.pathname.startsWith('/exam') ? ' active' : ''}`}
              onClick={() => navigate('/exam')}
            >
              My Dashboard
            </button>
          </div>
        )}

        {/* User pill */}
        <div className="shell-user">
          <div className="shell-avatar">{initial}</div>
          <div className="shell-user-info">
            <span className="shell-email">{user?.email}</span>
            <span className="shell-role-badge">{user?.roles[0]}</span>
          </div>
          <button className="shell-signout" onClick={() => void logout()}>
            Sign out
          </button>
        </div>
      </nav>

      <main className="shell-content">{children}</main>
    </div>
  );
}

// ── Shorthand: auth guard + shell + optional role guard ───────────────────
function Shell({ children, role }: { children: ReactNode; role?: string | string[] }) {
  return (
    <RequireAuth>
      <AppShell>
        {role ? <RequireRole role={role}>{children}</RequireRole> : children}
      </AppShell>
    </RequireAuth>
  );
}

export default function App() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />
      <Route path="/"                        element={<Shell>                             <HomePage />           </Shell>} />
      <Route path="/admin"                   element={<Shell role="Admin">                <AdminPage />          </Shell>} />
      <Route path="/users"                   element={<Shell role="SuperAdmin">           <UserManagementPage /> </Shell>} />
      <Route path="/reports/tests/:testId"   element={<Shell role="Admin">                <TestReportPage />     </Shell>} />
      <Route path="/batches"                 element={<Shell role={['Admin','SuperAdmin']}><BatchManagementPage /></Shell>} />
      <Route path="/exam"                    element={<Shell>                             <StudentDashboardPage /></Shell>} />
      <Route path="/exam/tests"              element={<Shell>                             <TestListPage />       </Shell>} />
      <Route path="/exam/tests/new"          element={<Shell role="Admin">                <TestBuilderPage />    </Shell>} />
      <Route path="/exam/tests/:id/edit"     element={<Shell role="Admin">                <TestBuilderPage />    </Shell>} />
      <Route path="/exam/assignments"        element={<Shell role={['Admin','SuperAdmin']}><AssignmentPage />    </Shell>} />
      <Route path="/exam/monitor"            element={<Shell role={['Admin','SuperAdmin']}><AdminMonitorPage /> </Shell>} />
      <Route path="/exam/take/:id"            element={<RequireAuth><TakeTestPage /></RequireAuth>} />
      <Route path="/exam/questions"            element={<Shell role={['Admin','SuperAdmin']}><QuestionBankPage /></Shell>} />
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}