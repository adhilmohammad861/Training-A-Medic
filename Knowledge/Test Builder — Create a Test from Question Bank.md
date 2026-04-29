**Epic:** Exam Domain  
**Assignee:** Mohammad Adil  
**Priority:** High  
**Story Points:** 2 

---

## Dependencies

| Story ID | Title | Status Required |
|---|---|---|
| AUTH-002 | Login & JWT | Done or Mock in place |
| AUTH-003 | User Management | Done or Mock in place |
| EXAM-001 | Question Bank Browse | Done |

---

## User Story

As an Admin, I want to build a test by selecting questions from the approved question bank so that I can assign it to students or batches.

---

## Acceptance Criteria

- [ ] Admin can create a new test with a title and description
- [ ] Admin can select questions from the approved question bank
- [ ] Each question in the test has a 2-minute timer enforced
- [ ] Admin can reorder questions within the test
- [ ] Admin can save the test as a draft or publish it
- [ ] Published tests are available for assignment
- [ ] Test details are persisted to the database

---

## Tasks

### UI
- [ ] Build Test Builder page with question selection from the question bank
- [ ] Implement drag and drop for question reordering
- [ ] Build test save as draft and publish actions
- [ ] Handle loading and error states

### API
- [ ] Implement `POST /tests` endpoint
- [ ] Implement `GET /tests` endpoint with pagination
- [ ] Implement `GET /tests/{id}` endpoint
- [ ] Implement `PUT /tests/{id}` endpoint
- [ ] Implement `DELETE /tests/{id}` endpoint

### Database
- [ ] Create Tests table with ID, title, description, status, training center ID
- [ ] Create Test Questions junction table with test ID, question ID, and order

---

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/tests` | Create a new test |
| GET | `/tests` | List all tests with pagination |
| GET | `/tests/{id}` | Get test details |
| PUT | `/tests/{id}` | Update test details |
| DELETE | `/tests/{id}` | Delete a test |

---

## Notes
- Mock AUTH-002 JWT locally in Sprint 1 — swap for real token once AUTH-002 is live.
- 2-minute per-question timer is a platform-wide rule — enforce at the API level, not just the UI.
- Coordinate with Fouzan Mohammed and Shoeb Ali on task split for this story.
