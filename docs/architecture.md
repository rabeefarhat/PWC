# PWC — architecture

*Status: the target picture. Each box is built in the lesson shown in brackets. Lumen University is fictional.*

## The whole picture

```text
 ┌──────────────────────────────────────────────┐                     Teachers · partner universities
 │ StudentHub API (ASP.NET Core 10, A07 + A13)   │                     grade files (CSV / XML)
 │ students · courses · enrolments (EF Core)     │◄─────────────┐               │ upload
 │ outbox ──► delivers "enrolment created"       │  confirmation │               ▼
 └───────────────┬──────────────────────────────┘  (invoiceId)  │   ┌───────────────────────────┐
                 │ OAuth 2.0 (Entra ID, managed identity)        │   │ Blob Storage               │
                 ▼                                               │   │  └─ Event Grid (A16) ──────┼──► Function: ValidateGradeFile
 ┌────────────────────────────────┐                              │   └───────────────────────────┘     Logic App: la-notify-teacher
 │ API Management (A15)            │                              │
 │ validate-jwt · rate limit       │                              │
 └───────────────┬────────────────┘                              │
                 ▼                                               │
 ┌──────────────────────────────────────────────────┐   late?   ┌──────────────────────────────┐
 │ PWC intake: PublishEnrolment (A06) /              │ ────────► │ Durable Functions (A12)       │
 │ wf-enrol-intake (Logic Apps Standard, A09)        │           │ wait for the teacher, timer,  │
 │ try/catch · retries · tracking id                 │           │ escalate, report the outcome  │
 │ wf-enrolment-batch: 2,000 at once (A11)           │           └──────────────┬───────────────┘
 └───────────────┬──────────────────────────────────┘                          │ approved → send
                 │ send                                                         ▼
 ┌───────────────────────────────────────────────────────────────────────────────────────────┐
 │ Service Bus (A05–A06)   queue enrolments-inbound                                          │
 │                         topic course-services → lms-team · timetable-team · library-team · unrouted
 └───────────────┬───────────────────────────────────────────────────────────────────────────┘
                 ▼                                         DLQ → alert (A06, A18)
 ┌──────────────────────────────────┐   SOAP/XML (A04, A10)   ┌──────────────────────────┐
 │ ProcessEnrolmentMessage (C#, A06)│ ──────────────────────► │ LedgerOne (finance)       │
 │ or wf-register-ledger (A10)       │   at LedgerOne's pace   │ SOAP mock (A04)           │
 └──────────────┬───────────────────┘                         └──────────────────────────┘
                └──── confirmation back to StudentHub (A07) ───────────────────────────────►
  Nightly: Data Factory pipeline + mapping data flow (A17) → enrolments per course for the dean's office
  Everything → Application Insights + Log Analytics (A18) · deployed by Bicep + pipeline (A18)
```

## Each box in one sentence

- **StudentHub API** — The university's student system, where a student enrols in a course; it saves the enrolment and its announcement together, so PWC always hears about it, even if PWC was down at that moment.
- **API Management** — The front door: it checks every caller's token, limits how fast callers can call, and gives other teams one stable address for PWC.
- **PWC intake** — Receives each enrolment, checks it again (PWC never trusts its input), answers 202 at once and puts the work in a queue; the batch workflow does the same for 2,000 enrolments without overwhelming anyone.
- **Durable Functions** — Holds a late enrolment for up to two days while the teacher decides, with a reminder and an escalation, then reports the outcome.
- **Service Bus** — The post office: the queue keeps each enrolment safe until it's processed, and the topic delivers each course-service task only to the team that owns it, with `unrouted` catching anything unknown.
- **ProcessEnrolmentMessage / wf-register-ledger** — Takes one enrolment off the queue, translates it into LedgerOne's XML and bills the tuition exactly once, even if the message arrives twice.
- **LedgerOne** — The old SOAP finance system that issues the invoice; it accepts at most five calls at a time.
- **Confirmation back to StudentHub** — Tells StudentHub the invoice number (or why the enrolment was rejected), so the student system shows the true status.
- **Blob Storage + Event Grid** — When a grade file is uploaded, an event announces it and a Function and a Logic App each react independently.
- **Data Factory** — Every night it moves and summarises enrolment data into the dean's report.
- **Application Insights + Log Analytics** — Collect every log and metric under one correlation id, and raise alerts, for example when the dead-letter queue fills.
- **Bicep + pipeline** — Describe the Azure resources as code and deploy everything automatically after the unit tests pass.

## How the systems talk

| Style | Used for | Example |
|---|---|---|
| Synchronous HTTP | when the caller needs the answer now | PWC asks StudentHub for a course's teacher |
| Messages (Service Bus) | work that must be done, possibly later | "register tuition for ENR-000123" |
| Events (Event Grid) | facts that anyone may react to | "a grade file was uploaded" |