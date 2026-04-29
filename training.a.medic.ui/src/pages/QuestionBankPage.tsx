import { useEffect, useState } from 'react';
import {
  getQuestionBank,
  getQuestionTopics,
  type QuestionBankDto,
} from '../api/examTests';
import '../exam.css';

const PAGE_SIZE = 15;

function optionText(q: QuestionBankDto, key: string): string {
  if (key === 'A') return q.optionA;
  if (key === 'B') return q.optionB;
  if (key === 'C') return q.optionC;
  return q.optionD;
}

// ── Question detail modal ──────────────────────────────────────────────────
function QuestionDetail({ q, onClose }: { q: QuestionBankDto; onClose: () => void }) {
  return (
    <div className="qb-detail-overlay" onClick={onClose}>
      <div className="qb-detail-card" onClick={(e) => e.stopPropagation()}>
        <div className="qb-detail-header">
          <span className="qb-topic-badge">{q.topic}</span>
          <button className="qb-close-btn" onClick={onClose}>✕</button>
        </div>
        <p className="qb-detail-text">{q.text}</p>
        <div className="qb-detail-options">
          {(['A', 'B', 'C', 'D'] as const).map((k) => (
            <div
              key={k}
              className={`qb-detail-option${q.correctAnswer === k ? ' correct' : ''}`}
            >
              <span className="qb-option-key">{k}</span>
              <span className="qb-option-label">{optionText(q, k)}</span>
              {q.correctAnswer === k && <span className="qb-correct-mark">✓ Correct</span>}
            </div>
          ))}
        </div>
        <p className="qb-detail-timer">⏱ {q.timerSeconds}s per question</p>
      </div>
    </div>
  );
}

// ── Page ───────────────────────────────────────────────────────────────────
export function QuestionBankPage() {
  const [questions,    setQuestions]    = useState<QuestionBankDto[]>([]);
  const [topics,       setTopics]       = useState<string[]>([]);
  const [loading,      setLoading]      = useState(true);
  const [error,        setError]        = useState<string | null>(null);
  const [page,         setPage]         = useState(1);
  const [totalCount,   setTotalCount]   = useState(0);
  const [topic,        setTopic]        = useState('');
  const [search,       setSearch]       = useState('');
  const [searchInput,  setSearchInput]  = useState('');
  const [selected,     setSelected]     = useState<QuestionBankDto | null>(null);

  const totalPages = Math.max(1, Math.ceil(totalCount / PAGE_SIZE));

  const load = async (p: number, t: string, s: string) => {
    setLoading(true);
    setError(null);
    try {
      const res = await getQuestionBank({
        page: p,
        pageSize: PAGE_SIZE,
        topic: t || undefined,
        search: s || undefined,
      });
      setQuestions(res.data.items);
      setTotalCount(res.data.totalCount);
    } catch {
      setError('Could not load questions. Make sure the Exam API is running.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { void load(page, topic, search); }, [page, topic, search]);

  useEffect(() => {
    getQuestionTopics()
      .then((r) => setTopics(r.data))
      .catch(() => {});
  }, []);

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    setPage(1);
    setSearch(searchInput);
  };

  const handleTopicChange = (t: string) => {
    setPage(1);
    setTopic(t);
  };

  const handleClear = () => {
    setPage(1);
    setTopic('');
    setSearch('');
    setSearchInput('');
  };

  return (
    <div className="exam-page">
      {selected && <QuestionDetail q={selected} onClose={() => setSelected(null)} />}

      <div className="exam-page-header">
        <h1>Question Bank</h1>
        <p className="exam-page-subtitle">
          {totalCount} approved question{totalCount !== 1 ? 's' : ''}
          {topic ? ` · ${topic}` : ''}
          {search ? ` · "${search}"` : ''}
        </p>
      </div>

      {/* Filters */}
      <div className="qb-filter-bar">
        <form className="qb-search-form" onSubmit={handleSearch}>
          <input
            className="qb-search-input"
            type="text"
            placeholder="Search questions…"
            value={searchInput}
            onChange={(e) => setSearchInput(e.target.value)}
          />
          <button className="exam-btn" type="submit">Search</button>
        </form>

        <select
          className="qb-topic-select"
          value={topic}
          onChange={(e) => handleTopicChange(e.target.value)}
        >
          <option value="">All Topics</option>
          {topics.map((t) => (
            <option key={t} value={t}>{t}</option>
          ))}
        </select>

        {(topic || search) && (
          <button className="exam-btn qb-clear-btn" type="button" onClick={handleClear}>
            Clear filters
          </button>
        )}
      </div>

      {/* States */}
      {error   && <p className="exam-status-msg error">{error}</p>}
      {!error && loading && <p className="exam-status-msg">Loading questions…</p>}
      {!error && !loading && questions.length === 0 && (
        <p className="exam-status-msg">No questions match your filters.</p>
      )}

      {/* List */}
      {!error && !loading && questions.length > 0 && (
        <>
          <div className="qb-list">
            {questions.map((q) => (
              <div key={q.id} className="qb-row" onClick={() => setSelected(q)}>
                <span className="qb-topic-badge">{q.topic}</span>
                <p className="qb-row-text">{q.text}</p>
                <span className="qb-row-hint">View →</span>
              </div>
            ))}
          </div>

          {/* Pagination */}
          <div className="exam-pagination">
            <button
              className="exam-btn"
              disabled={page <= 1}
              onClick={() => setPage((p) => p - 1)}
            >
              ← Prev
            </button>
            <span className="exam-page-info">Page {page} of {totalPages}</span>
            <button
              className="exam-btn"
              disabled={page >= totalPages}
              onClick={() => setPage((p) => p + 1)}
            >
              Next →
            </button>
          </div>
        </>
      )}
    </div>
  );
}
