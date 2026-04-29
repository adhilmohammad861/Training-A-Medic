import { useState } from 'react';
import { type QuestionDto } from '../api/examTests';
import '../exam.css';

interface Props {
  allQuestions: QuestionDto[];
  selectedIds: string[];
  onAdd: (question: QuestionDto) => void;
}

export function QuestionBankPanel({ allQuestions, selectedIds, onAdd }: Props) {
  const [search, setSearch] = useState('');
  const [topicFilter, setTopicFilter] = useState('');

  const topics = [...new Set(allQuestions.map((q) => q.topic))].sort();

  const filtered = allQuestions.filter((q) => {
    const matchSearch =
      q.text.toLowerCase().includes(search.toLowerCase()) ||
      q.topic.toLowerCase().includes(search.toLowerCase());
    const matchTopic = !topicFilter || q.topic === topicFilter;
    return matchSearch && matchTopic;
  });

  return (
    <div className="exam-panel">
      <h2 className="exam-panel-title">📚 Question Bank</h2>
      <p className="exam-panel-subtitle">Click a question to add it to the test</p>

      <div className="exam-filter-row">
        <input
          type="text"
          className="exam-form-input"
          placeholder="Search questions..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
        />
        <select
          className="exam-form-input"
          value={topicFilter}
          onChange={(e) => setTopicFilter(e.target.value)}
        >
          <option value="">All topics</option>
          {topics.map((topic) => <option key={topic} value={topic}>{topic}</option>)}
        </select>
      </div>

      <div>
        {filtered.length === 0 && (
          <p className="exam-status-msg">No questions match your filter.</p>
        )}
        {filtered.map((q) => {
          const isSelected = selectedIds.includes(q.id);
          return (
            <div
              key={q.id}
              className={`exam-question-card ${isSelected ? 'selected' : ''}`}
              onClick={() => !isSelected && onAdd(q)}
              title={isSelected ? 'Already added' : 'Click to add'}
            >
              <span className="exam-question-topic">{q.topic}</span>
              <p className="exam-question-text">{q.text}</p>
              <span className="exam-question-timer">⏱ {q.timerSeconds / 60} min</span>
              {isSelected && <span className="exam-added-badge">✓ Added</span>}
            </div>
          );
        })}
      </div>
    </div>
  );
}
