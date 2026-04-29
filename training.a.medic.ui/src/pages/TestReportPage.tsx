import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import jsPDF from 'jspdf';
import { useAuth } from '../context/AuthContext';

// ============================================================================
// TypeScript Interfaces
// ============================================================================

interface QuestionDetail {
  questionId: string;
  questionText: string;
  studentAnswer: string;
  answerScore: number;
  speedScore: number;
  totalScore: number;
  timeTakenMs: number;
  rationale: string;
}

interface StudentSubmission {
  studentId: string;
  studentName: string;
  overallScore: number;
  timeTakenSeconds: number;
  violationCount: number;
  submittedAt: string;
}

interface TestReport {
  testId: string;
  testName: string;
  totalStudents: number;
  averageScore: number;
  submissions: StudentSubmission[];
}

interface StudentDetail {
  sessionId: string;
  studentId: string;
  studentName: string;
  questions: QuestionDetail[];
}

// ============================================================================
// Mock Data
// ============================================================================

const mockTestReport: TestReport = {
  testId: 'dddddddd-0000-0000-0000-000000000001',
  testName: 'Clinical Assessment Test 1',
  totalStudents: 3,
  averageScore: 7.2,
  submissions: [
    {
      studentId: 'aaaaaaaa-0000-0000-0000-000000000001',
      studentName: 'Ahmed Hassan',
      overallScore: 8.5,
      timeTakenSeconds: 1800,
      violationCount: 0,
      submittedAt: '2026-04-21T10:30:00Z',
    },
    {
      studentId: 'bbbbbbbb-0000-0000-0000-000000000002',
      studentName: 'Sara Ali',
      overallScore: 6.0,
      timeTakenSeconds: 2100,
      violationCount: 1,
      submittedAt: '2026-04-21T10:45:00Z',
    },
    {
      studentId: 'cccccccc-0000-0000-0000-000000000003',
      studentName: 'Mohammed Khan',
      overallScore: 7.2,
      timeTakenSeconds: 1950,
      violationCount: 0,
      submittedAt: '2026-04-21T11:00:00Z',
    },
  ],
};

const mockStudentDetails: Record<string, StudentDetail> = {
  'aaaaaaaa-0000-0000-0000-000000000001': {
    sessionId: 'dddddddd-0000-0000-0000-000000000001',
    studentId: 'aaaaaaaa-0000-0000-0000-000000000001',
    studentName: 'Ahmed Hassan',
    questions: [
      {
        questionId: 'q1',
        questionText: 'Patient has chest pain. First action?',
        studentAnswer: 'Perform ECG and call cardiac support',
        answerScore: 8.5,
        speedScore: 1.0,
        totalScore: 9.5,
        timeTakenMs: 45000,
        rationale: 'Good clinical reasoning shown.',
      },
      {
        questionId: 'q2',
        questionText: 'Patient is unconscious. What do you do?',
        studentAnswer: 'Check airways and start CPR',
        answerScore: 7.5,
        speedScore: 2.0,
        totalScore: 9.5,
        timeTakenMs: 30000,
        rationale: 'Correct procedure followed.',
      },
    ],
  },
  'bbbbbbbb-0000-0000-0000-000000000002': {
    sessionId: 'dddddddd-0000-0000-0000-000000000002',
    studentId: 'bbbbbbbb-0000-0000-0000-000000000002',
    studentName: 'Sara Ali',
    questions: [
      {
        questionId: 'q1',
        questionText: 'Patient has chest pain. First action?',
        studentAnswer: 'Ask the patient to rest and call a nurse',
        answerScore: 4.0,
        speedScore: 0.0,
        totalScore: 4.0,
        timeTakenMs: 70000,
        rationale: 'Missing key clinical steps — ECG not mentioned.',
      },
      {
        questionId: 'q2',
        questionText: 'Patient is unconscious. What do you do?',
        studentAnswer: 'Call for help and wait for doctor',
        answerScore: 5.0,
        speedScore: 1.0,
        totalScore: 6.0,
        timeTakenMs: 55000,
        rationale: 'Partially correct but CPR not initiated.',
      },
    ],
  },
  'cccccccc-0000-0000-0000-000000000003': {
    sessionId: 'dddddddd-0000-0000-0000-000000000003',
    studentId: 'cccccccc-0000-0000-0000-000000000003',
    studentName: 'Mohammed Khan',
    questions: [
      {
        questionId: 'q1',
        questionText: 'Patient has chest pain. First action?',
        studentAnswer: 'Perform ECG and monitor vital signs',
        answerScore: 7.5,
        speedScore: 1.0,
        totalScore: 8.5,
        timeTakenMs: 50000,
        rationale: 'Good response, cardiac support could be mentioned.',
      },
      {
        questionId: 'q2',
        questionText: 'Patient is unconscious. What do you do?',
        studentAnswer: 'Check airways, start CPR and call emergency',
        answerScore: 8.0,
        speedScore: 1.5,
        totalScore: 9.5,
        timeTakenMs: 35000,
        rationale: 'Excellent response with correct procedure.',
      },
    ],
  },
};

// ============================================================================
// Styling
// ============================================================================

const btnStyle = (
  variant: 'primary' | 'danger' | 'ghost'
): React.CSSProperties => ({
  padding: '6px 14px',
  border: 'none',
  borderRadius: '4px',
  cursor: 'pointer',
  fontSize: '13px',
  background:
    variant === 'primary'
      ? '#0070f3'
      : variant === 'danger'
      ? '#e53e3e'
      : '#eee',
  color: variant === 'ghost' ? '#333' : '#fff',
});

const fieldStyle: React.CSSProperties = {
  display: 'flex',
  flexDirection: 'column',
  gap: '4px',
};

// ============================================================================
// Utility Functions
// ============================================================================

function secondsToMMSS(seconds: number): string {
  const mins = Math.floor(seconds / 60);
  const secs = seconds % 60;
  return `${mins}:${secs.toString().padStart(2, '0')}`;
}

function msToSeconds(ms: number): number {
  return Math.round(ms / 1000);
}

function formatDate(isoString: string): string {
  return new Date(isoString).toLocaleString();
}

function exportToPDF(testReport: TestReport): void {
  try {
    const doc = new jsPDF();
    let yPosition = 20;
    const pageWidth = doc.internal.pageSize.getWidth();
    const margin = 15;

    doc.setFont('helvetica', 'bold');
    doc.setFontSize(16);
    doc.text('Test Report', margin, yPosition);
    yPosition += 12;

    doc.setFont('helvetica', 'normal');
    doc.setFontSize(12);
    doc.text(`Test: ${testReport.testName}`, margin, yPosition);
    yPosition += 8;

    doc.setFontSize(10);
    doc.text(
      `Total Students: ${testReport.totalStudents}`,
      margin,
      yPosition
    );
    yPosition += 6;
    doc.text(
      `Average Score: ${testReport.averageScore.toFixed(2)}`,
      margin,
      yPosition
    );
    yPosition += 12;

    doc.setFont('helvetica', 'bold');
    doc.setFontSize(10);
    const col1 = margin;
    const col2 = margin + 80;
    const col3 = margin + 110;
    const col4 = margin + 145;

    doc.text('Student Name', col1, yPosition);
    doc.text('Score', col2, yPosition);
    doc.text('Time (mm:ss)', col3, yPosition);
    doc.text('Violations', col4, yPosition);

    doc.setDrawColor(200, 200, 200);
    doc.line(margin, yPosition + 2, pageWidth - margin, yPosition + 2);
    yPosition += 8;

    doc.setFont('helvetica', 'normal');
    testReport.submissions.forEach((submission) => {
      if (yPosition > 250) {
        doc.addPage();
        yPosition = 20;
      }
      doc.text(submission.studentName, col1, yPosition);
      doc.text(submission.overallScore.toFixed(1), col2, yPosition);
      doc.text(secondsToMMSS(submission.timeTakenSeconds), col3, yPosition);
      doc.text(submission.violationCount.toString(), col4, yPosition);
      yPosition += 8;
    });

    doc.setFontSize(9);
    doc.setTextColor(150, 150, 150);
    const footerY = doc.internal.pageSize.getHeight() - 10;
    doc.text(
      `Generated on ${new Date().toLocaleString()}`,
      pageWidth / 2,
      footerY,
      { align: 'center' }
    );

    doc.save(`test-report-${testReport.testId}.pdf`);
  } catch (error) {
    console.error('Failed to export PDF:', error);
    alert('Failed to export PDF');
  }
}

function exportToCSV(testReport: TestReport): void {
  try {
    const headers = [
      'Student Name',
      'Score',
      'Time (mm:ss)',
      'Violations',
      'Submitted At',
    ];
    const rows = testReport.submissions.map((submission) => [
      submission.studentName,
      submission.overallScore.toFixed(1),
      secondsToMMSS(submission.timeTakenSeconds),
      submission.violationCount.toString(),
      formatDate(submission.submittedAt),
    ]);

    let csv = headers.map((h) => `"${h}"`).join(',') + '\n';
    rows.forEach((row) => {
      csv += row.map((cell) => `"${cell}"`).join(',') + '\n';
    });

    const blob = new Blob([csv], { type: 'text/csv;charset=utf-8;' });
    const link = document.createElement('a');
    const url = URL.createObjectURL(blob);
    link.setAttribute('href', url);
    link.setAttribute('download', `test-report-${testReport.testId}.csv`);
    link.style.visibility = 'hidden';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
  } catch (error) {
    console.error('Failed to export CSV:', error);
    alert('Failed to export CSV');
  }
}

// ============================================================================
// Component
// ============================================================================

export function TestReportPage() {
  const { logout } = useAuth();

  const [testReport, setTestReport] = useState<TestReport | null>(null);
  const [selectedStudent, setSelectedStudent] =
    useState<StudentDetail | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let cancelled = false;
    (async () => {
      setLoading(true);
      setError(null);
      try {
        await new Promise((resolve) => setTimeout(resolve, 1000));
        if (cancelled) return;
        setTestReport(mockTestReport);
      } catch (err: unknown) {
        if (!cancelled) {
          setError(
            err instanceof Error
              ? err.message
              : 'Failed to load test report'
          );
        }
      } finally {
        if (!cancelled) setLoading(false);
      }
    })();
    return () => {
      cancelled = true;
    };
  }, []);

  const handleViewDetails = (studentId: string) => {
    const detail = mockStudentDetails[studentId] ?? null;
    setSelectedStudent(detail);
    setTimeout(() => {
      const detailSection = document.getElementById(
        'student-detail-section'
      );
      if (detailSection) {
        detailSection.scrollIntoView({ behavior: 'smooth' });
      }
    }, 100);
  };

  const handleCloseDetail = () => setSelectedStudent(null);
  const handleExportPDF = () => { if (testReport) exportToPDF(testReport); };
  const handleExportCSV = () => { if (testReport) exportToCSV(testReport); };

  return (
    <div className="page">
      <header className="top-bar">
        <h1>Single Test Report</h1>
        <button
          type="button"
          className="link-button"
          onClick={() => void logout()}
        >
          Sign out
        </button>
      </header>

      <section className="panel">
        <div
          style={{
            display: 'flex',
            justifyContent: 'space-between',
            alignItems: 'center',
            marginBottom: '20px',
          }}
        >
          <h2 style={{ margin: 0, fontSize: '18px' }}>Test Report Details</h2>
          <div style={{ display: 'flex', gap: '8px' }}>
            <button
              type="button"
              style={btnStyle('primary')}
              onClick={handleExportPDF}
              disabled={!testReport || loading}
            >
              Export PDF
            </button>
            <button
              type="button"
              style={btnStyle('primary')}
              onClick={handleExportCSV}
              disabled={!testReport || loading}
            >
              Export CSV
            </button>
          </div>
        </div>

        {error && (
          <p
            style={{
              padding: '12px',
              background: '#fed7d7',
              color: '#9b2c2c',
              borderRadius: '4px',
              marginBottom: '16px',
            }}
          >
            {error}
          </p>
        )}

        {loading && !testReport ? (
          <p className="muted">Loading…</p>
        ) : testReport ? (
          <>
            <div
              style={{
                display: 'flex',
                gap: '32px',
                padding: '16px',
                background: '#f9fafb',
                borderRadius: '4px',
                marginBottom: '20px',
                border: '1px solid #e5e7eb',
              }}
            >
              <div style={fieldStyle}>
                <span style={{ fontSize: '12px', color: '#666' }}>
                  Test Name
                </span>
                <span style={{ fontSize: '14px', fontWeight: 500 }}>
                  {testReport.testName}
                </span>
              </div>
              <div style={fieldStyle}>
                <span style={{ fontSize: '12px', color: '#666' }}>
                  Total Students
                </span>
                <span style={{ fontSize: '14px', fontWeight: 500 }}>
                  {testReport.totalStudents}
                </span>
              </div>
              <div style={fieldStyle}>
                <span style={{ fontSize: '12px', color: '#666' }}>
                  Average Score
                </span>
                <span style={{ fontSize: '14px', fontWeight: 500 }}>
                  {testReport.averageScore.toFixed(2)}
                </span>
              </div>
            </div>

            <h3
              style={{ margin: '20px 0 12px 0', fontSize: '14px', fontWeight: 600 }}
            >
              Student Submissions
            </h3>
            <table
              style={{
                width: '100%',
                borderCollapse: 'collapse',
                fontSize: '14px',
                marginBottom: '24px',
              }}
            >
              <thead>
                <tr
                  style={{
                    borderBottom: '2px solid #e2e8f0',
                    textAlign: 'left',
                  }}
                >
                  <th style={{ padding: '8px' }}>Student Name</th>
                  <th style={{ padding: '8px', textAlign: 'right' }}>
                    Score
                  </th>
                  <th style={{ padding: '8px', textAlign: 'right' }}>
                    Time Taken
                  </th>
                  <th style={{ padding: '8px', textAlign: 'right' }}>
                    Violations
                  </th>
                  <th style={{ padding: '8px' }}>Action</th>
                </tr>
              </thead>
              <tbody>
                {testReport.submissions.map((submission) => (
                  <tr
                    key={submission.studentId}
                    style={{
                      borderBottom: '1px solid #f0f0f0',
                      background:
                        selectedStudent?.studentId === submission.studentId
                          ? '#eff6ff'
                          : 'transparent',
                    }}
                  >
                    <td style={{ padding: '8px' }}>
                      {submission.studentName}
                    </td>
                    <td style={{ padding: '8px', textAlign: 'right' }}>
                      {submission.overallScore.toFixed(1)}
                    </td>
                    <td style={{ padding: '8px', textAlign: 'right' }}>
                      {secondsToMMSS(submission.timeTakenSeconds)}
                    </td>
                    <td style={{ padding: '8px', textAlign: 'right' }}>
                      {submission.violationCount}
                    </td>
                    <td style={{ padding: '8px' }}>
                      <button
                        type="button"
                        style={btnStyle('ghost')}
                        onClick={() =>
                          handleViewDetails(submission.studentId)
                        }
                      >
                        View Details
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>

            {selectedStudent && (
              <div
                id="student-detail-section"
                style={{
                  padding: '20px',
                  background: '#f9fafb',
                  borderRadius: '4px',
                  border: '1px solid #e5e7eb',
                  marginTop: '24px',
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
                  <h3
                    style={{
                      margin: 0,
                      fontSize: '14px',
                      fontWeight: 600,
                    }}
                  >
                    Student Details — {selectedStudent.studentName}
                  </h3>
                  <button
                    type="button"
                    style={btnStyle('ghost')}
                    onClick={handleCloseDetail}
                  >
                    ✕ Close
                  </button>
                </div>

                <div
                  style={{
                    display: 'grid',
                    gridTemplateColumns: '1fr 1fr',
                    gap: '16px',
                    marginBottom: '20px',
                    padding: '12px',
                    background: '#fff',
                    borderRadius: '4px',
                  }}
                >
                  <div style={fieldStyle}>
                    <span
                      style={{
                        fontSize: '12px',
                        color: '#666',
                        fontWeight: 500,
                      }}
                    >
                      Session ID
                    </span>
                    <span
                      style={{ fontSize: '13px', fontFamily: 'monospace' }}
                    >
                      {selectedStudent.sessionId}
                    </span>
                  </div>
                  <div style={fieldStyle}>
                    <span
                      style={{
                        fontSize: '12px',
                        color: '#666',
                        fontWeight: 500,
                      }}
                    >
                      Student ID
                    </span>
                    <span
                      style={{ fontSize: '13px', fontFamily: 'monospace' }}
                    >
                      {selectedStudent.studentId}
                    </span>
                  </div>
                </div>

                <h4
                  style={{
                    margin: '16px 0 12px 0',
                    fontSize: '13px',
                    fontWeight: 600,
                  }}
                >
                  Question Breakdown
                </h4>
                <div
                  style={{ display: 'flex', flexDirection: 'column', gap: '12px' }}
                >
                  {selectedStudent.questions.map((question, idx) => (
                    <div
                      key={question.questionId}
                      style={{
                        padding: '12px',
                        background: '#fff',
                        borderRadius: '4px',
                        border: '1px solid #e5e7eb',
                      }}
                    >
                      <div style={{ marginBottom: '8px' }}>
                        <strong style={{ fontSize: '13px' }}>
                          Question {idx + 1}:
                        </strong>
                        <p style={{ margin: '4px 0 0 0', fontSize: '13px' }}>
                          {question.questionText}
                        </p>
                      </div>

                      <div style={{ marginBottom: '8px' }}>
                        <span
                          style={{
                            fontSize: '12px',
                            color: '#666',
                            fontWeight: 500,
                          }}
                        >
                          Student Answer:
                        </span>
                        <p style={{ margin: '2px 0', fontSize: '13px' }}>
                          {question.studentAnswer}
                        </p>
                      </div>

                      <div
                        style={{
                          display: 'grid',
                          gridTemplateColumns: '1fr 1fr 1fr',
                          gap: '12px',
                          marginBottom: '8px',
                          padding: '8px',
                          background: '#f3f4f6',
                          borderRadius: '3px',
                        }}
                      >
                        <div style={fieldStyle}>
                          <span
                            style={{
                              fontSize: '11px',
                              color: '#666',
                              fontWeight: 500,
                            }}
                          >
                            Answer Score
                          </span>
                          <span style={{ fontSize: '13px', fontWeight: 600 }}>
                            {question.answerScore.toFixed(1)}
                          </span>
                        </div>
                        <div style={fieldStyle}>
                          <span
                            style={{
                              fontSize: '11px',
                              color: '#666',
                              fontWeight: 500,
                            }}
                          >
                            Speed Score
                          </span>
                          <span style={{ fontSize: '13px', fontWeight: 600 }}>
                            {question.speedScore.toFixed(1)}
                          </span>
                        </div>
                        <div style={fieldStyle}>
                          <span
                            style={{
                              fontSize: '11px',
                              color: '#666',
                              fontWeight: 500,
                            }}
                          >
                            Total Score
                          </span>
                          <span style={{ fontSize: '13px', fontWeight: 600 }}>
                            {question.totalScore.toFixed(1)}
                          </span>
                        </div>
                      </div>

                      <div style={{ marginBottom: '8px' }}>
                        <span
                          style={{
                            fontSize: '12px',
                            color: '#666',
                            fontWeight: 500,
                          }}
                        >
                          Time Taken:
                        </span>
                        <span style={{ fontSize: '13px', marginLeft: '4px' }}>
                          {msToSeconds(question.timeTakenMs)} seconds
                        </span>
                      </div>

                      <div>
                        <span
                          style={{
                            fontSize: '12px',
                            color: '#666',
                            fontWeight: 500,
                          }}
                        >
                          Rationale:
                        </span>
                        <p
                          style={{
                            margin: '4px 0 0 0',
                            fontSize: '13px',
                            fontStyle: 'italic',
                          }}
                        >
                          {question.rationale}
                        </p>
                      </div>
                    </div>
                  ))}
                </div>
              </div>
            )}
          </>
        ) : (
          <p className="muted">No test report data available.</p>
        )}
      </section>

      <nav className="nav-links">
        <Link to="/">← Back to Home</Link>
      </nav>
    </div>
  );
}