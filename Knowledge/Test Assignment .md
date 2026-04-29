**Epic:** Exam Domain  
**Assignee:** Fouzan Mohammed  
**Priority:** High  
**Story Points:** 2

---

## Dependencies

| Story ID | Title | Status Required |
|---|---|---|
| AUTH-002 | Login & JWT | Done or Mock in place |
| AUTH-003 | User Management | Done or Mock in place |
| AUTH-007 | Batch Management | Done or Mock in place |
| EXAM-002 | Test Builder | Done |

---

## User Story

As an Admin, I want to assign a published test to individual students or entire batches so that they can take the test within a specified time window.

---

## Acceptance Criteria

- [ ] Admin can assign a published test to an individual student or a batch
- [ ] Admin can set a start and end date for the test assignment
- [ ] Students receive a notification when a test is assigned to them
- [ ] Assigned tests appear on the student's dashboard
- [ ] A test cannot be assigned to the same student twice
- [ ] Assignment details are persisted to the database

---

## Tasks

### UI
- [ ] Build Test Assignment page with student and batch selection
- [ ] Build date range picker for assignment window
- [ ] Handle loading and error states

### API
- [ ] Implement `POST /assignments` endpoint
- [ ] Implement `GET /assignments` endpoint with pagination
- [ ] Implement `GET /assignments/{id}` endpoint
- [ ] Implement `DELETE /assignments/{id}` endpoint

### Database
- [ ] Create Assignments table with ID, test ID, student ID, batch ID, start date, end date, status

---

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/assignments` | Assign a test to a student or batch |
| GET | `/assignments` | List all assignments with pagination |
| GET | `/assignments/{id}` | Get assignment details |
| DELETE | `/assignments/{id}` | Delete an assignment |

---

## Notes
- Mock AUTH-002 JWT locally — swap for real token once AUTH-002 is live.
- Student notification on assignment uses SNS — coordinate with Yasin Muhammad on SNS configuration.
- Coordinate with Mohammad Adil on task split for this story.
