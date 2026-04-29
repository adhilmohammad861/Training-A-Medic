**Epic:** Exam Domain  
**Assignee:** Shoeb Ali  
**Priority:** High  
**Story Points:** 1
**Sprint:** Sprint 2  

---

## Dependencies

| Story ID | Title | Status Required |
|---|---|---|
| AUTH-002 | Login & JWT | Done or Mock in place |
| AUTH-003 | User Management | Done or Mock in place |
| EXAM-003 | Test Assignment | Done |

---

## User Story

As a Student, I want to view all my assigned tests on my dashboard so that I know which tests are pending, upcoming, and completed.

---

## Acceptance Criteria

- [ ] Student can view all assigned tests on their dashboard
- [ ] Tests are grouped by status — Pending, Upcoming, and Completed
- [ ] Each test displays the title, assigned date, and deadline
- [ ] Student can click on a pending test to start it
- [ ] Expired tests are marked as missed and cannot be started
- [ ] Dashboard data is scoped to the logged-in student only

---

## Tasks

### UI
- [ ] Build Student Dashboard page with test status grouping
- [ ] Build test card component showing title, assigned date, and deadline
- [ ] Handle loading and error states

### API
- [ ] Implement `GET /students/{id}/assignments` endpoint with status filter

### Database
- [ ] No schema changes required — uses existing Assignments table

---

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/students/{id}/assignments` | Get all assignments for a student with status filter |

---

## Notes
- Mock AUTH-002 JWT locally — swap for real token once AUTH-002 is live.
- Dashboard data must be strictly scoped to the logged-in student — enforce at the API level.
- Coordinate with Mohammad Adil and Fouzan Mohammed on task split.
ho