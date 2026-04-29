import { useEffect, useState } from 'react';
import {
  getMonitorAssignments,
  getAssignmentAnswers,
  getAssignmentViolations,
  type AssignmentMonitorDto,
  type AnswerDto,
  type ViolationDto,
} from '../api/examAssignments';
import '../exam.css';

const STATUS_OPTIONS = ['All', 'Active', 'Completed', 'Expired', 'Cancelled'];

function fmt(dateStr: string | null) {
  if (!dateStr) return '—';
  return new Date(dateStr).toLocaleDateString('en-GB', {
    day: '2-digit', month: 'short', year: 'numeric',
  });
}

function fmtTime(dateStr: string) {
  return new Date(dateStr).toLocaleString('en-GB', {
    day: '2-digit', month: 'short', year: 'numeric',
    hour: '2-digit', minute: '2-digit',
  });
}

export function AdminMonitorPage() {
  const [assignments, setAssignments] = useState<AssignmentMonitorDto[]>([]);
  const [statusFilter, setStatusFilter] = useState('All');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const [selectedId, setSelectedId] = useState<string | null>(null);
  const [detailTab, setDetailTab] = useState<'answers' | 'violations'>('answers');
  const [answers, setAnswers] = useState<AnswerDto[]>([]);
  const [violations, setViolations] = useState<ViolationDto[]>([]);
  const [detailLoading, setDetailLoading] = useState(false);

  useEffect(() => {
    load();
  }, [statusFilter]);

  async function load() {
    setLoading(true);
    setError('');
    setSelectedId(null);
    try {
      const res = await getMonitorAssignments(statusFilter === 'All' ? undefined : statusFilter);
      setAssignments(res.data);
    } catch {
      setError('Failed to load monitor data.');
    } finally {
      setLoading(false);
    }
  }

  async function openDetail(id: string) {
    if (selectedId === id) {
      setSelectedId(null);
      return;
    }
    setSelectedId(id);
    setDetailTab('answers');
    setDetailLoading(true);
    try {
      const [answersRes, violationsRes] = await Promise.all([
        getAssignmentAnswers(id),
        getAssignmentViolations(id),
      ]);
      setAnswers(answersRes.data);
      setViolations(violationsRes.data);
    } catch {
      setAnswers([]);
      setViolations([]);
    } finally {
      setDetailLoading(false);
    }
  }

  const selectedAssignment = assignments.find((a) => a.id === selectedId);

  return (
    <div className="exam-page">
      <div className="exam-page-header">
        <h1>Activity Monitor</h1>
      </div>

      {/* Filter bar */}
      <div className="monitor-filter-bar">
        <label className="monitor-filter-label">Status</label>
        <select
          className="monitor-filter-select"
          value={statusFilter}
          onChange={(e) => setStatusFilter(e.target.value)}
        >
          {STATUS_OPTIONS.map((s) => (
            <option key={s} value={s}>{s}</option>
          ))}
        </select>
        <span className="monitor-count">
          {assignments.length} assignment{assignments.length !== 1 ? 's' : ''}
        </span>
      </div>

      {error && <div className="exam-status-msg error">{error}</div>}

      {loading ? (
        <div className="exam-status-msg">Loading...</div>
      ) : assignments.length === 0 ? (
        <div className="exam-status-msg">No assignments found.</div>
      ) : (
        <>
          <table className="exam-tests-table monitor-table">
            <thead>
              <tr>
                <th>Student / Batch</th>
                <th>Test</th>
                <th>Start</th>
                <th>End</th>
                <th>Status</th>
                <th>Violations</th>
                <th>Submitted</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              {assignments.map((a) => (
                <tr key={a.id} className={selectedId === a.id ? 'monitor-row-selected' : ''}>
                  <td>{a.studentName ?? a.batchName ?? '—'}</td>
                  <td>{a.testTitle}</td>
                  <td>{fmt(a.startDate)}</td>
                  <td>{fmt(a.endDate)}</td>
                  <td>
                    <span className={`monitor-badge monitor-badge-${a.status.toLowerCase()}`}>
                      {a.status}
                    </span>
                  </td>
                  <td>
                    {a.violationCount > 0 ? (
                      <span className="monitor-violation-count danger">{a.violationCount}</span>
                    ) : (
                      <span className="monitor-violation-count">{a.violationCount}</span>
                    )}
                  </td>
                  <td>{fmt(a.submittedAt)}</td>
                  <td>
                    <button
                      className="exam-btn sm"
                      onClick={() => void openDetail(a.id)}
                    >
                      {selectedId === a.id ? 'Close' : 'View →'}
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>

          {/* Detail panel */}
          {selectedId && selectedAssignment && (
            <div className="monitor-detail-panel">
              <div className="monitor-detail-header">
                <div>
                  <strong>{selectedAssignment.testTitle}</strong>
                  <span className="monitor-detail-student">
                    {selectedAssignment.studentName ?? selectedAssignment.batchName ?? '—'}
                  </span>
                </div>
                <button className="exam-btn sm" onClick={() => setSelectedId(null)}>✕ Close</button>
              </div>

              <div className="monitor-detail-tabs">
                <button
                  className={`monitor-detail-tab${detailTab === 'answers' ? ' active' : ''}`}
                  onClick={() => setDetailTab('answers')}
                >
                  Answers {answers.length > 0 && `(${answers.length})`}
                </button>
                <button
                  className={`monitor-detail-tab${detailTab === 'violations' ? ' active' : ''}`}
                  onClick={() => setDetailTab('violations')}
                >
                  Violations {violations.length > 0 && (
                    <span className="monitor-violation-count danger" style={{ marginLeft: 6 }}>
                      {violations.length}
                    </span>
                  )}
                </button>
              </div>

              {detailLoading ? (
                <div className="exam-status-msg" style={{ padding: '16px 0' }}>Loading...</div>
              ) : detailTab === 'answers' ? (
                answers.length === 0 ? (
                  <div className="exam-status-msg" style={{ padding: '16px 0' }}>No answers submitted yet.</div>
                ) : (
                  <table className="exam-tests-table" style={{ marginTop: 0 }}>
                    <thead>
                      <tr>
                        <th>Question</th>
                        <th>Answer</th>
                        <th>Time Taken</th>
                        <th>Answered At</th>
                      </tr>
                    </thead>
                    <tbody>
                      {answers.map((a) => (
                        <tr key={a.questionId}>
                          <td style={{ maxWidth: 400 }}>{a.questionText}</td>
                          <td><strong>{a.selectedOption}</strong></td>
                          <td>{a.timeTakenSeconds}s</td>
                          <td>{fmtTime(a.answeredAt)}</td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                )
              ) : (
                violations.length === 0 ? (
                  <div className="exam-status-msg" style={{ padding: '16px 0' }}>No violations recorded.</div>
                ) : (
                  <table className="exam-tests-table" style={{ marginTop: 0 }}>
                    <thead>
                      <tr>
                        <th>Type</th>
                        <th>Occurred At</th>
                      </tr>
                    </thead>
                    <tbody>
                      {violations.map((v) => (
                        <tr key={v.id}>
                          <td><span className="monitor-violation-type">{v.type}</span></td>
                          <td>{fmtTime(v.occurredAt)}</td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                )
              )}
            </div>
          )}
        </>
      )}
    </div>
  );
}
