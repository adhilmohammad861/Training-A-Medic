import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { getQuestions, getTestById, createTest, updateTest, type QuestionDto } from '../api/examTests';
import { QuestionBankPanel } from '../components/QuestionBankPanel';
import { SortableQuestionList } from '../components/SortableQuestionList';
import '../exam.css';

export function TestBuilderPage() {
  const navigate = useNavigate();
  const { id } = useParams<{ id: string }>();
  const isEditing = Boolean(id);

  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');
  const [currentStatus, setCurrentStatus] = useState('Draft');
  const [allQuestions, setAllQuestions] = useState<QuestionDto[]>([]);
  const [selectedQuestions, setSelectedQuestions] = useState<QuestionDto[]>([]);
  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const init = async () => {
      setLoading(true);
      setError(null);
      try {
        const [questionsRes, testRes] = await Promise.all([
          getQuestions(),
          isEditing && id ? getTestById(id) : Promise.resolve(null),
        ]);
        setAllQuestions(questionsRes.data);
        if (testRes) {
          const t = testRes.data;
          setTitle(t.title);
          setDescription(t.description);
          setCurrentStatus(t.status);
          setSelectedQuestions(t.questions);
        }
      } catch {
        setError('Failed to load data. Make sure the exam API is running.');
      } finally {
        setLoading(false);
      }
    };
    init();
  }, [id]);

  const handleAddQuestion = (question: QuestionDto) => {
    if (selectedQuestions.find((q) => q.id === question.id)) return;
    setSelectedQuestions([...selectedQuestions, question]);
  };

  const handleRemoveQuestion = (questionId: string) => {
    setSelectedQuestions(selectedQuestions.filter((q) => q.id !== questionId));
  };

  const handleSave = async (publishOverride?: string) => {
    if (!title.trim()) {
      alert('Please enter a test title.');
      return;
    }
    setSaving(true);
    setError(null);
    try {
      const payload = {
        title: title.trim(),
        description: description.trim(),
        status: publishOverride ?? currentStatus,
        questionIds: selectedQuestions.map((q) => q.id),
      };

      if (isEditing && id) {
        await updateTest(id, payload);
      } else {
        await createTest(payload);
      }
      navigate('/admin');
    } catch {
      setError('Failed to save test. Please try again.');
    } finally {
      setSaving(false);
    }
  };

  if (loading) return <div className="exam-page"><p className="exam-status-msg">Loading...</p></div>;

  return (
    <div className="exam-page">
      {/* ── Breadcrumb ── */}
      <div className="page-breadcrumb">
        <button className="page-breadcrumb-link" onClick={() => navigate('/admin')}>Tests</button>
        <span className="page-breadcrumb-sep">/</span>
        <span className="page-breadcrumb-current">{isEditing ? 'Edit Test' : 'Create Test'}</span>
      </div>

      <div className="exam-page-header">
        <h1>{isEditing ? 'Edit Test' : 'Create Test'}</h1>
      </div>

      {error && <p className="exam-status-msg error">{error}</p>}

      <div className="exam-form-group">
        <label htmlFor="title">Title *</label>
        <input
          id="title"
          type="text"
          className="exam-form-input"
          placeholder="e.g. Cardiology Fundamentals Quiz"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          maxLength={200}
        />
      </div>
      <div className="exam-form-group">
        <label htmlFor="description">Description</label>
        <textarea
          id="description"
          className="exam-form-input"
          placeholder="Optional description for this test..."
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          rows={3}
          maxLength={1000}
        />
      </div>

      <div className="exam-builder-panels">
        <QuestionBankPanel
          allQuestions={allQuestions}
          selectedIds={selectedQuestions.map((q) => q.id)}
          onAdd={handleAddQuestion}
        />
        <SortableQuestionList
          questions={selectedQuestions}
          onReorder={setSelectedQuestions}
          onRemove={handleRemoveQuestion}
        />
      </div>

      <div className="exam-builder-footer">
        <button className="exam-btn" onClick={() => navigate('/admin')}>← Back to Tests</button>
        <button
          className="exam-btn secondary"
          disabled={saving}
          onClick={() => handleSave('Draft')}
        >
          {saving ? 'Saving...' : 'Save as Draft'}
        </button>
        <button
          className="exam-btn primary"
          disabled={saving || selectedQuestions.length === 0}
          onClick={() => handleSave('Published')}
        >
          {saving ? 'Publishing...' : 'Publish Test'}
        </button>
      </div>
    </div>
  );
}
