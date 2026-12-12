# Glossary

*Every term in my own words. Each lesson adds its new terms.*

## A01 — Integration, Azure and Git

### Integration
- **Integration** — making separate systems exchange data and trigger each other's work automatically and reliably, without anyone retyping.
- **System** — one piece of software that owns a job and its data (StudentHub owns enrolments, LedgerOne owns invoices).
- **Point-to-point** — every system connected directly to every system it needs; n × (n − 1) / 2 connections.
- **Hub-and-spoke / integration layer** — every system connects once to a central platform that translates and routes.
- **Event-driven** — systems publish facts to a broker; interested systems subscribe; publishers don't know their consumers.
- **iPaaS** — a cloud platform for building integrations without managing servers (Logic Apps, MuleSoft, Boomi).
- **BizTalk Server** — Microsoft's older on-premises integration product, often migrated to Logic Apps Standard.
- **Enterprise Integration Patterns** — the named catalogue of integration solutions: channel, publish-subscribe, router, translator, dead letter channel, idempotent receiver, splitter, aggregator, process manager.

### APIs and HTTP
- **API** — the contract for how one program asks another for data or work; it hides the server's internals.
- **Client / server** — the program that asks / the program that answers (roles in one call, not permanent labels).
- **Endpoint** — one address on a server that does one thing, e.g. `POST /api/enrolments`.
- **HTTP / HTTPS** — the request/response format of APIs; HTTPS is HTTP over an encrypted connection.
- **Method** — the verb of a request: GET (read), POST (create/submit), PUT (replace), PATCH (change part), DELETE (remove).
- **Header** — a labelled piece of metadata on a request or response (`Content-Type`, `x-correlation-id`).
- **Body** — the content of a request or response, e.g. an enrolment as JSON.
- **Status code** — three digits saying how it went; 2xx success, 4xx the caller must fix something, 5xx the server side failed.
- **202 Accepted** — "I've got it, I'll do it later"; the normal answer when work is queued.
- **502 / 503 / 504** — the system behind me failed / I'm down or busy / the system behind me was too slow.

### Data formats
- **JSON** — text format of labelled values: object, array, string, number, boolean, null.
- **ISO 8601** — the international date format `YYYY-MM-DD`, used in every integration payload.
- **XML** — text format of nested, tagged elements with optional attributes.
- **Element / attribute / root element** — `<Name>value</Name>` / `name="value"` inside a tag / the one element that wraps the whole document.
- **Namespace** — a unique "surname" for element names, so two `<Course>` elements from different families can't be confused.
- **XSD** — a schema describing exactly which XML is valid.
- **SOAP** — an older XML-based way of calling a service, used by LedgerOne.

### Communication
- **Synchronous** — the caller waits for the result (a phone call); it shares the receiver's slowness and failures.
- **Asynchronous** — the caller hands the work over and carries on (a letter); sender and receiver are decoupled in time.
- **Queue** — a waiting line of messages, kept safely until a consumer takes them.
- **Message** — a request for work that must be handled ("do this").
- **Event** — a notification that something happened; zero or many may react ("this happened").
- **Broker** — the service in the middle that stores and delivers messages or events.
- **Publisher / subscriber** — who sends / who listens.

### Azure Integration Services
- **Logic Apps** — visual workflows that orchestrate steps and connect systems through connectors.
- **Connector** — a ready-made Logic Apps adapter for one system.
- **Azure Functions** — small pieces of my own C# code that Azure runs when a trigger fires.
- **Trigger** — what starts a Function or workflow: an HTTP request, a timer, a message.
- **Durable Functions** — Functions that run a long, multi-step process in code and can wait for days.
- **Service Bus** — an enterprise message broker with queues, topics and dead-lettering.
- **Event Grid** — routes events to subscribers.
- **API Management** — a managed front door for APIs: security, rate limits, transformation.
- **Data Factory** — moves and transforms data in bulk, on a schedule.
- **IaaS / PaaS / serverless** — I manage VMs / I deploy apps onto a managed platform / I deploy code that runs only when triggered and scales automatically.

### Azure basics and cost
- **Tenant** — my organisation's identity directory (Microsoft Entra ID).
- **Subscription** — the billing boundary: resources billed together.
- **Resource group** — a folder of resources with one lifecycle; delete it and everything inside goes.
- **Resource** — one Azure thing (a Function app, a namespace, a storage account).
- **Region** — the data-centre location (West Europe, Belgium Central).
- **Tag** — a `name=value` label for finding and reporting costs (`project=pwc`).
- **Budget** — an amount per period with email alerts; it does not stop spending, and its data is about a day late.

### Git and Visual Studio
- **Git / GitHub** — the save-point program / the website that hosts repositories and pull requests.
- **Repository** — a folder plus its full history.
- **Commit** — one save point with a message.
- **Branch** — a parallel line of commits; `main` is the official one.
- **Push / pull** — send my commits to GitHub / fetch new commits from GitHub.
- **Remote (origin)** — the copy of the repository on GitHub.
- **Pull request** — a request to merge a branch, where changes are reviewed first.
- **Merge / merge commit** — combine a branch into another / the commit that records it.
- **Tag** — a permanent name on one commit; lightweight = name only.
- **.gitignore** — paths Git must never track.
- **Solution (.slnx) / project (.csproj)** — the binder that groups projects / one buildable thing.