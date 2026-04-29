**Epic:** Exam Domain  
**Assignee:** Mohammad Adil  
**Priority:** High  
**Story Points:** 3

---

## Dependencies

| Story ID | Title | Status Required |
|---|---|---|
| AUTH-002 | Login & JWT | Done or Mock in place |
| AUTH-003 | User Management | Done or Mock in place |

---

## User Story

As an Admin, I want to browse and search the approved question bank so that I can select questions when building a test.

---

## Acceptance Criteria

- [ ] Admin can view all approved questions in a paginated list on the UI
- [ ] Questions can be filtered by KPI and difficulty
- [ ] Questions can be searched by keyword
- [ ] Each question displays its KPI, score criteria, and answer options
- [ ] Only approved questions are visible in the question bank

---

## Tasks

### UI
- [ ] Build Question Bank page with paginated list, filters, and keyword search
- [ ] Build Question detail view showing KPI, score criteria, and answer options
- [ ] Handle loading and error states

### API
- [ ] Implement `GET /questions` endpoint with pagination, filters, and search
- [ ] Implement `GET /questions/{id}` endpoint

### Database
- [ ] Create Questions table with ID, KPI ID, content, answer options, score criteria, status, training center ID

---

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/questions` | List approved questions with pagination and filters |
| GET | `/questions/{id}` | Get question details |

---

## Notes
- Mock AUTH-002 JWT locally in Sprint 1 — swap for real token once AUTH-002 is live.
- Only questions with an approved status should be returned by this endpoint.
- Questions are generated and approved via the RAG pillar — coordinate with @roysond  on the question status flow.
