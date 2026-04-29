**Epic:** Exam Domain  
**Assignee:** Fouzan Mohammed  
**Priority:** Medium  
**Story Points:** 1

---

## Dependencies

| Story ID | Title | Status Required |
|---|---|---|
| AUTH-002 | Login & JWT | Done or Mock in place |
| AUTH-003 | User Management | Done or Mock in place |
| EXAM-003 | Test Assignment | Done |
| EXAM-005 | Take Test | Done |

---

## User Story

As an Admin, I want to monitor student test activity in real time so that I can track progress, violations, and submission status across all assigned tests.

---

## Acceptance Criteria

- [ ] Admin can view a list of all active and completed test assignments
- [ ] Each assignment shows the student name, test name, status, violations count, and submission time
- [ ] Admin can drill into a specific assignment to see per-question answer and time taken
- [ ] Admin can view the full violation log for a specific assignment
- [ ] Data is scoped to the Admin's training center only

---

## Tasks

### UI
- [ ] Build Activity Monitor page with assignment list and status indicators
- [ ] Build assignment detail view showing per-question answers and time taken
- [ ] Build violation log view for a specific assignment
- [ ] Handle loading and error states

### API
- [ ] Implement `GET /assignments` endpoint with status filter and training center scope
- [ ] Implement `GET /assignments/{id}/answers` endpoint
- [ ] Implement `GET /assignments/{id}/violations` endpoint

### Database
- [ ] No schema changes required — uses existing Assignments, Answers, and Violations tables

---

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/assignments` | List assignments with status filter scoped to training center |
| GET | `/assignments/{id}/answers` | Get per-question answers for an assignment |
| GET | `/assignments/{id}/violations` | Get violation log for an assignment |

---

## Notes
- Mock AUTH-002 JWT locally — swap for real token once AUTH-002 is live.
- Data must be strictly scoped to the Admin's training center — enforce at the API level.
- Violation and answer data originates from EXAM-005 — coordinate with Shoeb Ali.
