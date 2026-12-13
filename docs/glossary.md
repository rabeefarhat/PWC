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


## A02 — Just enough C#, and the first Azure Function

### Azure Functions
- **Azure Function** — one method that the Functions runtime runs when its trigger fires.
- **Trigger** — what starts a Function: an HTTP request, a timer, a queue message.
- **Binding** — a declared connection for data in or out of a Function; the trigger is the input binding.
- **Functions host** — the Azure program that listens for triggers and calls my code.
- **Isolated worker model** — my code runs in its own .NET process, separate from the host; I choose the .NET version.
- **In-process model** — the retired model where code ran inside the host's process; support ended 10 Nov 2026.
- **Process** — one running program with its own memory.
- **Program.cs** — start-up code that builds and runs the worker.
- **host.json** — runtime settings, the same locally and in Azure.
- **local.settings.json** — settings for my laptop only; never committed. `local.settings.example.json` is the committed template.
- **Azurite** — local emulator of Azure Storage; `UseDevelopmentStorage=true` points `AzureWebJobsStorage` at it.
- **Authorization level** — Anonymous, Function (needs a function key) or Admin. Not enforced locally: a local 200 proves nothing about security.
- **Function key** — a shared secret sent as `?code=` or `x-functions-key`; it keeps strangers out but says nothing about who is calling.
- **Route** — the URL path a Function listens on, after `/api/`.
- **ASP.NET Core integration** — HTTP Functions take an `HttpRequest` and return an `IActionResult`.
- **Deserialize** — turn JSON text into a C# object.
- **415 Unsupported Media Type** — "I don't accept that format", e.g. a body not declared as JSON.
- **Cold start** — the first call after idle is slower while an instance starts.
- **.http file** — saved HTTP requests in Visual Studio; `@var`, `{{var}}`, `###`, a blank line before the body.
- **Breakpoint / F5 / F9 / F10 / F11 / Locals** — pause here / run with debugger / set breakpoint / step over / step into / see variable values.

### C#
- **namespace / using** — a family name for types / "I'll use that family without its full name".
- **Implicit usings** — common namespaces switched on for every file by the project.
- **class / sealed / static** — a container for code and data / can't be inherited / belongs to the class, not an object.
- **Method / parameter / return type / void** — named block of code / its input / what it gives back / gives nothing back.
- **string, int, bool, decimal, DateOnly, DateTimeOffset** — text, whole number, true/false, exact number (money), calendar date, moment with UTC offset.
- **var** — the compiler infers the type; still one fixed type.
- **null / `?`** — no value / "this may be null".
- **const / readonly** — fixed at compile time / can't be reassigned after creation.
- **record** — a data type: one-line declaration, equal by value, immutable.
- **if / else, `!`, `||`, `&&`** — decisions, not, or, and.
- **List<T> / HashSet<T>** — ordered list / set without duplicates (`Add` returns false for a duplicate).
- **foreach** — do something for each item.
- **String interpolation `$"…"` / verbatim string `@"…"`** — values inside text / backslashes kept literally.
- **Collection expression `[]`** — create a list or set inline.
- **`=>` expression-bodied member** — a one-line method.
- **Exception / try / catch** — "this couldn't complete" / run this / handle that specific failure.
- **Thread** — a worker that runs code; a server has a limited pool.
- **async / await / Task<T>** — the method waits on I/O without holding the thread / "a T, later".
- **Attribute** — a `[label]` other code reads, e.g. `[Function]`, `[HttpTrigger]`.
- **Regular expression** — a text pattern; use `[0-9]` and `\z` for IDs.
- **Object initializer / target-typed new** — `new X { Prop = … }` / `new(…)` when the type is already known.