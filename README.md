# PWC — an integration platform for a fictional university

> **My learning project.** I'm building PWC to learn Azure integration development, from an empty repository to a deployed, monitored platform. **Lumen University and all of its systems are fictional**, and nothing here has run in production.

## The story

Lumen University (fictional; Belgium; 20,000 students on campuses in Brussels, Antwerp and Ghent) runs systems that were never designed to talk to each other:

- **StudentHub** — the student system, with a JSON REST API (built in this repository from A07).
- **LedgerOne** — a 15-year-old finance system that only speaks SOAP/XML and falls over if it's called too fast (a mock, from A04).
- **Course services** — the LMS, timetable and library teams, who each want one message per task.
- **Teachers**, who approve late enrolments and upload grade files, and the **dean's office**, which wants a nightly report.

**PWC** connects them. Its main use case: *a student enrols in a course*. PWC validates the enrolment, translates it from JSON to XML, bills the tuition in LedgerOne exactly once, sends course-service tasks to the teams that own them, confirms the invoice number back to StudentHub, and logs every step under one correlation id.

## Status

| Step | What PWC can do | State |
|---|---|---|
| A01 | Repository, architecture sketch, glossary, sample enrolment, Azure guard rails | ✅ |
| A02 | First Azure Functions: `Ping` and `ValidateEnrolment`, run and debugged locally, called from `http/pwc.http` | ✅ |
| A03 | DI, configuration, logging, unit tests, deployed to Azure | next |

The architecture is described in [`docs/architecture.md`](docs/architecture.md); the vocabulary in [`docs/glossary.md`](docs/glossary.md).

## Repository layout (it grows lesson by lesson)

```text
PWC.slnx     Visual Studio solution (C# projects, from A02)
src/         Azure Functions, the LedgerOne mock, the StudentHub API
tests/       xUnit unit tests (from A03)
logicapps/   Logic Apps Consumption exports and the Standard project (VS Code)
samples/     example JSON, XML, SOAP and CSV files
http/        requests for Visual Studio's .http client (from A02)
docs/        architecture, glossary, decisions, runbook
```

## Rules this repository follows

- **No secrets in Git, ever.** `local.settings.json`, `*.env.json.user` and local emulator data are git-ignored from the first commit.
- **Every change goes through a pull request**, and each lesson's merge commit is tagged (`A01`, `A02`, …).
- **No real personal data.** The samples use invented people on `.example` domains, and logs will never contain full names or emails.


## Running it

1. Open `PWC.slnx` in Visual Studio 2026 and press **F5** (Visual Studio starts Azurite automatically).
2. Open `http/pwc.http` and click **Send request** above any request.
3. Copy `src/PWC.Functions/local.settings.example.json` to `local.settings.json` if it's missing; that file is git-ignored on purpose.