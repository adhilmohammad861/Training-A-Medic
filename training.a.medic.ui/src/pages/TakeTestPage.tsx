import axios from 'axios';
import { useEffect, useRef, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import {
  getAssignmentQuestions,
  startAssignment,
  recordAnswer,
  logViolation,
  completeAssignment,
  type TestQuestionDto,
} from '../api/examAssignments';
import '../exam.css';

type AnswerRecord = {
  questionId: string;
  selectedOption: string;
  timeTakenSeconds: number;
};

export function TakeTestPage() {
  const { id }    = useParams<{ id: string }>();
  const navigate  = useNavigate();

  const [loading,        setLoading]        = useState(true);
  const [error,          setError]          = useState('');
  const [testTitle,      setTestTitle]      = useState('');
  const [questions,      setQuestions]      = useState<TestQuestionDto[]>([]);
  const [currentIndex,   setCurrentIndex]   = useState(0);
  const [selectedOption, setSelectedOption] = useState('');
  const [timeLeft,       setTimeLeft]       = useState(120);
  const [answers,        setAnswers]        = useState<AnswerRecord[]>([]);
  const [violations,     setViolations]     = useState<string[]>([]);
  const [submitted,      setSubmitted]      = useState(false);
  const [submitting,     setSubmitting]     = useState(false);
  const [violationMsg,   setViolationMsg]   = useState('');

  // Refs keep closures fresh inside timer & event handlers
  const currentIndexRef    = useRef(0);
  const selectedOptionRef  = useRef('');
  const answersRef         = useRef<AnswerRecord[]>([]);
  const questionsRef       = useRef<TestQuestionDto[]>([]);
  const violationsRef      = useRef<string[]>([]);
  const submittedRef       = useRef(false);
  const questionStartRef   = useRef(Date.now());
  const timerRef           = useRef<ReturnType<typeof setInterval> | null>(null);

  currentIndexRef.current   = currentIndex;
  selectedOptionRef.current = selectedOption;
  answersRef.current        = answers;
  questionsRef.current      = questions;
  violationsRef.current     = violations;
  submittedRef.current      = submitted;

  // ── Load questions ──────────────────────────────────────────────────────
  useEffect(() => {
    if (!id) return;
    getAssignmentQuestions(id)
      .then((res) => {
        setTestTitle(res.data.testTitle);
        setQuestions(res.data.questions);
        questionsRef.current = res.data.questions;
        if (res.data.questions.length > 0) {
          setTimeLeft(res.data.questions[0].timerSeconds);
        }
        questionStartRef.current = Date.now();
        setLoading(false);

        // Signal API that test has started, then enter fullscreen
        void startAssignment(id).catch(() => {/* non-blocking */});
        void document.documentElement.requestFullscreen?.().catch(() => {/* user may deny */});
      })
      .catch((err) => {
        let msg = 'Failed to load test. Please try again.';
        if (axios.isAxiosError(err)) {
          const status = err.response?.status;
          const serverMsg = err.response?.data?.error as string | undefined;
          if (!err.response) {
            msg = 'Cannot reach the exam server. Make sure the Exam API is running.';
          } else if (status === 401) {
            msg = 'Your session has expired. Please log in again.';
          } else if (status === 403) {
            msg = 'You are not assigned to this test.';
          } else if (status === 404) {
            msg = 'Assignment not found.';
          } else if (status === 400) {
            msg = serverMsg ?? 'This test is not currently available.';
          } else if (serverMsg) {
            msg = serverMsg;
          }
        }
        setError(msg);
        setLoading(false);
      });
  }, [id]);

  // ── Advance to next question / submit ───────────────────────────────────
  const advanceFn = () => {
    const idx = currentIndexRef.current;
    const qs  = questionsRef.current;
    const q   = qs[idx];
    if (!q || submittedRef.current) return;

    const timeTaken = Math.min(
      q.timerSeconds,
      Math.max(1, Math.round((Date.now() - questionStartRef.current) / 1000)),
    );

    const answerRecord = {
      questionId: q.id,
      selectedOption: selectedOptionRef.current,
      timeTakenSeconds: timeTaken,
    };

    const newAnswers = [...answersRef.current, answerRecord];
    answersRef.current = newAnswers;
    setAnswers(newAnswers);

    // Record this answer immediately via the dedicated endpoint (fire-and-forget)
    if (id) void recordAnswer(id, answerRecord).catch(() => {/* non-blocking — complete() is the source of truth */});

    const nextIndex = idx + 1;
    if (nextIndex >= qs.length) {
      void doSubmit(newAnswers);
    } else {
      currentIndexRef.current   = nextIndex;
      selectedOptionRef.current = '';
      setCurrentIndex(nextIndex);
      setSelectedOption('');
      setTimeLeft(qs[nextIndex].timerSeconds);
      questionStartRef.current = Date.now();
    }
  };

  const advanceRef = useRef(advanceFn);
  advanceRef.current = advanceFn;

  // ── Submit ──────────────────────────────────────────────────────────────
  async function doSubmit(finalAnswers: AnswerRecord[]) {
    if (!id || submittedRef.current) return;
    submittedRef.current = true;
    setSubmitting(true);
    if (timerRef.current) clearInterval(timerRef.current);

    // Exit fullscreen on submit
    if (document.fullscreenElement) {
      void document.exitFullscreen().catch(() => {/* ignore */});
    }

    try {
      await completeAssignment(id, {
        answers:    finalAnswers,
        violations: violationsRef.current,
      });
      setSubmitted(true);
    } catch {
      submittedRef.current = false;
      setError('Submission failed. Please try again.');
      setSubmitting(false);
    }
  }

  // ── Countdown timer (resets per question) ───────────────────────────────
  useEffect(() => {
    if (loading || questions.length === 0) return;
    if (timerRef.current) clearInterval(timerRef.current);

    timerRef.current = setInterval(() => {
      setTimeLeft((t) => {
        if (t <= 1) {
          clearInterval(timerRef.current!);
          advanceRef.current();
          return 0;
        }
        return t - 1;
      });
    }, 1000);

    return () => { if (timerRef.current) clearInterval(timerRef.current); };
  }, [currentIndex, loading, questions.length]);

  // ── Violation detection ─────────────────────────────────────────────────
  useEffect(() => {
    if (loading) return;

    const log = (type: string) => {
      if (submittedRef.current) return;
      const updated = [...violationsRef.current, type];
      violationsRef.current = updated;
      setViolations(updated);
      setViolationMsg(`⚠ Violation detected: ${type.replace(/([A-Z])/g, ' $1').trim()}`);
      setTimeout(() => setViolationMsg(''), 3500);
      // Fire-and-forget to the new dedicated endpoint
      if (id) void logViolation(id, type).catch(() => {/* non-blocking */});
    };

    const onVisibility   = () => { if (document.hidden) log('TabSwitch'); };
    const onBlur         = () => log('WindowBlur');
    const onFullscreen   = () => { if (!document.fullscreenElement) log('FullscreenExit'); };

    const onKeyDown = (e: KeyboardEvent) => {
      // Block Escape (exits fullscreen), F11 (toggle fullscreen), Alt+Tab (switch window)
      if (e.key === 'Escape' || e.key === 'F11' || (e.altKey && e.key === 'Tab')) {
        e.preventDefault();
        log('KeyboardShortcut');
      }
    };

    document.addEventListener('visibilitychange', onVisibility);
    window.addEventListener('blur', onBlur);
    document.addEventListener('fullscreenchange', onFullscreen);
    document.addEventListener('keydown', onKeyDown);

    return () => {
      document.removeEventListener('visibilitychange', onVisibility);
      window.removeEventListener('blur', onBlur);
      document.removeEventListener('fullscreenchange', onFullscreen);
      document.removeEventListener('keydown', onKeyDown);
    };
  }, [loading, id]);

  // ── Render ──────────────────────────────────────────────────────────────

  if (submitted) {
    return (
      <div className="take-test-confirmation">
        <div className="take-test-confirmation-card">
          <div className="take-test-check">✓</div>
          <h1>Test Submitted</h1>
          <p>Your answers have been recorded successfully.</p>
          {violations.length > 0 && (
            <p className="take-test-violations-note">
              {violations.length} violation{violations.length !== 1 ? 's' : ''} were logged during this session.
            </p>
          )}
          <button className="exam-btn primary" onClick={() => navigate('/exam')}>
            Back to Dashboard
          </button>
        </div>
      </div>
    );
  }

  if (loading) return <div className="take-test-loading">Loading test…</div>;

  if (error) {
    return (
      <div className="take-test-error">
        <p>{error}</p>
        <button className="exam-btn" onClick={() => navigate('/exam')}>Back to Dashboard</button>
      </div>
    );
  }

  if (questions.length === 0) {
    return (
      <div className="take-test-error">
        <p>This test has no questions. Contact your instructor.</p>
        <button className="exam-btn" onClick={() => navigate('/exam')}>Back to Dashboard</button>
      </div>
    );
  }

  const q           = questions[currentIndex];
  const isLast      = currentIndex === questions.length - 1;
  const progressPct = (currentIndex / questions.length) * 100;
  const timerPct    = (timeLeft / q.timerSeconds) * 100;
  const timerDanger = timeLeft <= 30;

  const OPTIONS = [
    { key: 'A', label: q.optionA },
    { key: 'B', label: q.optionB },
    { key: 'C', label: q.optionC },
    { key: 'D', label: q.optionD },
  ];

  return (
    <div className="take-test-page">
      {/* Header */}
      <div className="take-test-header">
        <span className="take-test-title">{testTitle}</span>
        <span className="take-test-progress-text">
          Question {currentIndex + 1} of {questions.length}
        </span>
        <span className={`take-test-timer${timerDanger ? ' danger' : ''}`}>
          ⏱ {Math.floor(timeLeft / 60)}:{String(timeLeft % 60).padStart(2, '0')}
        </span>
      </div>

      {/* Progress bar + timer bar */}
      <div className="take-test-bars">
        <div className="take-test-progress-bar">
          <div className="take-test-progress-fill" style={{ width: `${progressPct}%` }} />
        </div>
        <div className="take-test-timer-bar">
          <div
            className={`take-test-timer-fill${timerDanger ? ' danger' : ''}`}
            style={{ width: `${timerPct}%` }}
          />
        </div>
      </div>

      {/* Violation banner */}
      {violationMsg && (
        <div className="take-test-violation-banner">{violationMsg}</div>
      )}

      {/* Question card */}
      <div className="take-test-body">
        <div className="take-test-question-card">
          <span className="take-test-topic-badge">{q.topic}</span>
          <p className="take-test-question-text">{q.text}</p>

          <div className="take-test-options">
            {OPTIONS.map(({ key, label }) => (
              <button
                key={key}
                className={`take-test-option${selectedOption === key ? ' selected' : ''}`}
                onClick={() => {
                  setSelectedOption(key);
                  selectedOptionRef.current = key;
                }}
              >
                <span className="take-test-option-key">{key}</span>
                <span className="take-test-option-label">{label}</span>
              </button>
            ))}
          </div>

          <div className="take-test-footer">
            <span className="take-test-hint">
              {selectedOption ? '' : 'No answer selected — timer will auto-advance'}
            </span>
            <button
              className="exam-btn primary take-test-next-btn"
              onClick={() => advanceRef.current()}
              disabled={submitting}
            >
              {submitting ? 'Submitting…' : isLast ? 'Submit Test' : 'Next →'}
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}
