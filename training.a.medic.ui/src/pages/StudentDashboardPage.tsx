import { useEffect, useState } from 'react';
import { Navigate, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { getMyAssignments, type AssignmentSummaryDto } from '../api/examAssignments';
import '../exam.css';

// ── Derived status computed client-side from dates + API status ────────────
type DashboardStatus = 'pending' | 'upcoming' | 'completed' | 'missed';

function getDashboardStatus(a: AssignmentSummaryDto): DashboardStatus {
  if (a.status === 'Completed') return 'completed';
  const now = new Date();
  const start = new Date(a.startDate);
  const end = new Date(a.endDate);
  if (now < start) return 'upcoming';
  if (now > end) return 'missed';
  return 'pending';
}

// ── Date formatting helpers ────────────────────────────────────────────────
function fmtDate(iso: string) {
  return new Date(iso).toLocaleDateString('en-GB', {
    day: 'numeric', month: 'short', year: 'numeric',
  });
}

function daysUntil(iso: string) {
  const diff = new Date(iso).getTime() - Date.now();
  const days = Math.ceil(diff / (1000 * 60 * 60 * 24));
  if (days === 0) return 'today';
  if (days === 1) return 'tomorrow';
  if (days > 0) return `in ${days} days`;
  return `${Math.abs(days)} days ago`;
}

// ── Single assignment card ─────────────────────────────────────────────────
function AssignmentCard({ a, status }: { a: AssignmentSummaryDto; status: DashboardStatus }) {
  const navigate = useNavigate();
  const badgeLabel: Record<DashboardStatus, string> = {
    pending:   'Pending',
    upcoming:  'Upcoming',
    completed: 'Completed',
    missed:    'Missed',
  };

  return (
    <div className={`assignment-card ${status}`}>
      <div className="assignment-card-header">
        <span className={`assignment-card-badge ${status}`}>{badgeLabel[status]}</span>
      </div>

      <h3 className="assignment-card-title">{a.testTitle}</h3>

      <div className="assignment-card-meta">
        <span>Assigned: {fmtDate(a.createdAt)}</span>
        <span className="assignment-card-sep">·</span>
        {status === 'completed' ? (
          <span className="assignment-card-completed-date">Submitted ✓</span>
        ) : (
          <span className={`assignment-card-deadline ${status === 'missed' ? 'missed' : ''}`}>
            Deadline: {fmtDate(a.endDate)}
            {status !== 'missed' && (
              <span className="assignment-card-countdown"> ({daysUntil(a.endDate)})</span>
            )}
          </span>
        )}
      </div>

      {status === 'upcoming' && (
        <p className="assignment-card-note">
          Starts {fmtDate(a.startDate)} · {daysUntil(a.startDate)}
        </p>
      )}

      {status === 'missed' && (
        <p className="assignment-card-note missed">Window closed — contact your instructor.</p>
      )}

      {status === 'pending' && (
        <button
          className="exam-btn primary assignment-card-action"
          onClick={() => navigate(`/exam/take/${a.id}`)}
        >
          Start Test →
        </button>
      )}
    </div>
  );
}

// ── Section with heading + cards ───────────────────────────────────────────
function DashboardSection({
  title,
  status,
  items,
  emptyMsg,
}: {
  title: string;
  status: DashboardStatus;
  items: AssignmentSummaryDto[];
  emptyMsg: string;
}) {
  return (
    <section className={`dashboard-section ${status}`}>
      <h2 className="dashboard-section-title">
        {title}
        <span className="dashboard-section-count">{items.length}</span>
      </h2>
      {items.length === 0 ? (
        <p className="dashboard-empty">{emptyMsg}</p>
      ) : (
        <div className="dashboard-cards">
          {items.map((a) => (
            <AssignmentCard key={a.id} a={a} status={status} />
          ))}
        </div>
      )}
    </section>
  );
}

// ── Page ───────────────────────────────────────────────────────────────────
export function StudentDashboardPage() {
  const { user } = useAuth();
  const isAdmin = user?.roles.some((r) => ['admin', 'superadmin'].includes(r.toLowerCase()));

  const [assignments, setAssignments] = useState<AssignmentSummaryDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (isAdmin) return; // don't fetch — will redirect below
    (async () => {
      try {
        const res = await getMyAssignments();
        setAssignments(res.data);
      } catch {
        setError('Failed to load your assignments. Make sure the exam API is running.');
      } finally {
        setLoading(false);
      }
    })();
  }, [isAdmin]);

  // Admins have no student assignments — redirect to their home
  if (isAdmin) return <Navigate to="/admin" replace />;

  const grouped = {
    pending:   assignments.filter((a) => getDashboardStatus(a) === 'pending'),
    upcoming:  assignments.filter((a) => getDashboardStatus(a) === 'upcoming'),
    completed: assignments.filter((a) => getDashboardStatus(a) === 'completed'),
    missed:    assignments.filter((a) => getDashboardStatus(a) === 'missed'),
  };

  if (loading) return <div className="exam-page"><p className="exam-status-msg">Loading your dashboard…</p></div>;
  if (error)   return <div className="exam-page"><p className="exam-status-msg error">{error}</p></div>;

  return (
    <div className="exam-page student-dashboard">
      <div className="exam-page-header">
        <h1>My Dashboard</h1>
        <p className="dashboard-subtitle">
          {assignments.length === 0
            ? 'No tests assigned yet.'
            : `${grouped.pending.length} pending · ${grouped.upcoming.length} upcoming · ${grouped.completed.length} completed`}
        </p>
      </div>

      {assignments.length === 0 ? (
        <div className="dashboard-empty-state">
          <p>No tests have been assigned to you yet.</p>
          <p className="dashboard-empty-note">Check back later or contact your instructor.</p>
        </div>
      ) : (
        <>
          <DashboardSection
            title="Pending"
            status="pending"
            items={grouped.pending}
            emptyMsg="No pending tests right now."
          />
          <DashboardSection
            title="Upcoming"
            status="upcoming"
            items={grouped.upcoming}
            emptyMsg="No upcoming tests scheduled."
          />
          <DashboardSection
            title="Completed"
            status="completed"
            items={grouped.completed}
            emptyMsg="No completed tests yet."
          />
          <DashboardSection
            title="Missed"
            status="missed"
            items={grouped.missed}
            emptyMsg="No missed tests."
          />
        </>
      )}
    </div>
  );
}
