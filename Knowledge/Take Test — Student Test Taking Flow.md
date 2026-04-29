**Epic:** Exam Domain  
**Assignee:** Shoeb Ali  
**Priority:** High  
**Story Points:** 3 

---

## Dependencies

| Story ID | Title | Status Required |
|---|---|---|
| AUTH-002 | Login & JWT | Done or Mock in place |
| EXAM-003 | Test Assignment | Done |
| EXAM-004**Epic:** Scoring & Reporting  
**Assignee:** Sheik Omar  
**Priority:** High  
**Story Points:** 3


---

## Dependencies

| Story ID | Title | Status Required |
|---|---|---|
| AUTH-002 | Login & JWT | Done or Mock in place |
| EXAM-005 | Take Test | Done |

---

## User Story

As a platform, I want to automatically grade a student's test submission using the Claude API so that scores are calculated accurately based on KPI criteria and answer speed.

---

## Acceptance Criteria

- [ ] Scoring is triggered automatically upon test submission
- [ ] Claude API grades each answer based on the question's KPI score criteria
- [ ] Answer speed is factored into the score per question
- [ ] Overall score is calculated and persisted to the database
- [ ] Scoring job is processed asynchronously via SQS
- [ ] Failed scoring jobs are retried automatically
- [ ] Scoring results are available for the Reporting pillar to consume

---

## Tasks

### UI
- [ ] No UI changes required for this story

### API
- [ ] Implement SQS consumer to pick up submitted test jobs
- [ ] Implement Claude API integration to grade answers against KPI score criteria
- [ ] Implement answer speed scoring logic
- [ ] Implement overall score calculation
- [ ] Implement `GET /assignments/{id}/scores` endpoint

### Database
- [ ] Create Scores table with ID, assignment ID, question ID, answer score, speed score, total score

---

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/assignments/{id}/scores` | Get scores for a submitted assignment |

---

## Phase 2 Note
> Phase 1 scores are calculated via the Claude API on submission. Phase 2 may introduce configurable scoring weights per KPI — no rebuild required, scoring logic will be extended.

---

## Notes
- SQS queue configuration is owned by Yasin Muhammad — coordinate before starting API tasks.
- Claude API integration should be paced deliberately — team has limited AI experience.(@roysond Will come in when the KPI implementation is added)
- Score data structure must be agreed with Mohammad Adil's team before EXAM-008 is built.
- Abdul Rizwan and Musa Syed (once transitioned) to support Sheik Omar on this story given complexity.
 | Student Dashboard | Done |

---

## User Story

As a Student, I want to take an assigned test in a secure browser environment so that my answers and answer speed are recorded and any attempt to leave the test is detected and logged.

---

## Acceptance Criteria

- [ ] Test launches in fullscreen mode on the browser
- [ ] Student cannot exit fullscreen without triggering a violation
- [ ] Tab switching, window blur, and keyboard shortcuts (Alt+Tab, Escape, F11) are detected and logged as violations
- [ ] Each question is displayed one at a time with a 2-minute countdown timer
- [ ] Timer automatically advances to the next question when it expires
- [ ] Student's answer and time taken per question are recorded
- [ ] Student cannot navigate back to a previously answered question
- [ ] Test is automatically submitted when all questions are answered or time expires
- [ ] Student sees a confirmation screen upon test submission

---

## Tasks

### UI
- [ ] Implement browser fullscreen lock on test start using the Fullscreen API
- [ ] Detect and log violations — tab switch, window blur, fullscreen exit, restricted keyboard shortcuts
- [ ] Build violation overlay warning shown to student on violation detection
- [ ] Build single question view with 2-minute countdown timer
- [ ] Implement auto-advance logic when timer expires
- [ ] Build test submission confirmation screen
- [ ] Handle loading and error states

### API
- [ ] Implement `POST /assignments/{id}/start` endpoint
- [ ] Implement `POST /assignments/{id}/answers` endpoint to record answer and time taken
- [ ] Implement `POST /assignments/{id}/submit` endpoint
- [ ] Implement `POST /assignments/{id}/violations` endpoint to log browser violations

### Database
- [ ] Create Answers table with ID, assignment ID, question ID, selected answer, time taken
- [ ] Create Violations table with ID, assignment ID, violation type, timestamp

---

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/assignments/{id}/start` | Start a test |
| POST | `/assignments/{id}/answers` | Record answer and time taken per question |
| POST | `/assignments/{id}/submit` | Submit the test |
| POST | `/assignments/{id}/violations` | Log a browser violation |

---

## Phase 2 Note
> Phase 1 enforces security at the browser level using the Fullscreen API and browser event listeners. Phase 2 will introduce a dedicated lockdown browser (downloadable application) that adds a second, harder enforcement layer on top of what is built here. No rebuild required — Phase 2 extends this flow.

---

## Notes
- Answer and time taken data feeds directly into the Scoring pillar — coordinate with Sheik Omar.
- Consider splitting UI and API tasks across Shoeb Ali and Fouzan Mohammed given complexity.
