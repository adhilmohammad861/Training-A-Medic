import {
  DndContext,
  closestCenter,
  PointerSensor,
  useSensor,
  useSensors,
  type DragEndEvent,
} from '@dnd-kit/core';
import {
  SortableContext,
  verticalListSortingStrategy,
  useSortable,
  arrayMove,
} from '@dnd-kit/sortable';
import { CSS } from '@dnd-kit/utilities';
import { type QuestionDto } from '../api/examTests';
import '../exam.css';

interface ItemProps {
  question: QuestionDto;
  index: number;
  onRemove: (id: string) => void;
}

function SortableItem({ question, index, onRemove }: ItemProps) {
  const { attributes, listeners, setNodeRef, transform, transition, isDragging } =
    useSortable({ id: question.id });

  const style: React.CSSProperties = {
    transform: CSS.Transform.toString(transform),
    transition,
    opacity: isDragging ? 0.5 : 1,
  };

  return (
    <div ref={setNodeRef} style={style} className="exam-sortable-item">
      <span className="exam-drag-handle" {...attributes} {...listeners} title="Drag to reorder">
        ⠿
      </span>
      <span className="exam-item-index">{index + 1}.</span>
      <div className="exam-item-content">
        <span className="exam-question-topic">{question.topic}</span>
        <p className="exam-question-text">{question.text}</p>
        <span className="exam-question-timer">⏱ {question.timerSeconds / 60} min</span>
      </div>
      <button
        className="exam-btn sm danger"
        onClick={() => onRemove(question.id)}
        title="Remove question"
      >
        ✕
      </button>
    </div>
  );
}

interface Props {
  questions: QuestionDto[];
  onReorder: (questions: QuestionDto[]) => void;
  onRemove: (id: string) => void;
}

export function SortableQuestionList({ questions, onReorder, onRemove }: Props) {
  const sensors = useSensors(useSensor(PointerSensor));

  const handleDragEnd = ({ active, over }: DragEndEvent) => {
    if (!over || active.id === over.id) return;
    const oldIndex = questions.findIndex((q) => q.id === active.id);
    const newIndex = questions.findIndex((q) => q.id === over.id);
    onReorder(arrayMove(questions, oldIndex, newIndex));
  };

  return (
    <div className="exam-panel">
      <h2 className="exam-panel-title">📝 Selected Questions</h2>
      <p className="exam-panel-subtitle">
        {questions.length === 0
          ? 'No questions added yet — pick from the bank on the left.'
          : `${questions.length} question${questions.length !== 1 ? 's' : ''} — drag to reorder`}
      </p>

      {questions.length > 0 && (
        <DndContext sensors={sensors} collisionDetection={closestCenter} onDragEnd={handleDragEnd}>
          <SortableContext items={questions.map((q) => q.id)} strategy={verticalListSortingStrategy}>
            <div>
              {questions.map((q, i) => (
                <SortableItem key={q.id} question={q} index={i} onRemove={onRemove} />
              ))}
            </div>
          </SortableContext>
        </DndContext>
      )}
    </div>
  );
}
