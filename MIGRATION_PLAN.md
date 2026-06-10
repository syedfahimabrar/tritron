# TritronJudge — Total Migration Plan

**From:** .NET Framework 4.5.2 (ASP.NET MVC 5 + EF6 + Windows-service workers, SQL Server, Razor/jQuery UI)
**To:** .NET 10 (ASP.NET Core Web API) + React 19 SPA + PostgreSQL + Linux multi-container Docker

---

## 1. Current State (inventory)

| Project | Tech today | Role |
|---|---|---|
| `TritronJudge` | ASP.NET MVC 5, Web API 2, SignalR 2.2.3, OWIN, Razor, jQuery/Bootstrap 3, Ninject, AutoMapper 4, ASP.NET Identity 2.2 (cookie) | Web app + REST API + realtime hubs |
| `DAL` | EF6, Repository + UnitOfWork, code-first Migrations, SQL Server | Data access |
| `Model` | POCO entities | Domain model |
| `Contracts` / `GlobalAssets` | shared interfaces/assets | Shared libs |
| `Worker`, `LocalWorker` | Windows Service (`ServiceBase`), **DB polling** | Compile + run submissions |
| `RestrictedProcess` | **Windows Job Objects + restricted tokens (P/Invoke)** | Sandbox for untrusted code |
| `Compile Worker` | WCF `.svc` | Alt compile endpoint |
| `AzureCompiler` | Azure WebJobs | Alt cloud compiler |

**Key facts that shape the migration**
- Languages: C++ (g++) implemented; settings reference C#, Java, Python compilers.
- Web ↔ Worker is **DB polling** (`GetSubmissionForProcessing`), not a queue.
- Auth is **cookie-based** ASP.NET Identity (server-rendered).
- UI is **server-rendered Razor** — there is **no React** yet; the frontend is a full new build, not a port.
- The sandbox is the hardest part: it is **deeply Windows-coupled** and must be **fully reimplemented** for Linux.

---

## 2. Target Architecture

```
                    ┌─────────────────────────┐
   Browser  ─────▶  │  nginx  (serves React)  │
                    └───────────┬─────────────┘
                                │ /api  /hubs (reverse proxy)
                    ┌───────────▼─────────────┐
                    │  API (ASP.NET Core 10)  │  REST + SignalR + JWT auth
                    │  EF Core 10 (Npgsql)    │
                    └──────┬──────────┬───────┘
                           │          │
                  ┌────────▼───┐  ┌───▼─────────┐
                  │ PostgreSQL │  │  RabbitMQ   │  (submission queue)
                  └────────────┘  └───┬─────────┘
                                      │ consume
                          ┌───────────▼─────────────┐
                          │ Judge Worker (N replicas)│  .NET 10 BackgroundService
                          │  compile + sandbox-run   │  Linux, isolate/nsjail
                          └──────────────────────────┘
```

**Stack decisions**
- **Runtime:** .NET 10 (current LTS, released Nov 2025) — newest *and* long-term-supported, so no trade-off between latest and stability.
- **Backend:** ASP.NET Core Web API (controllers) + SignalR Core. Drop OWIN/WCF entirely.
- **Frontend:** React 19 + TypeScript + Vite, served by nginx. State/data via TanStack Query; SignalR JS client for live standings/verdicts.
- **DB:** PostgreSQL 16, EF Core 10 + `Npgsql.EntityFrameworkCore.PostgreSQL`.
- **Auth:** ASP.NET Core Identity + **JWT** (bearer) since the client is now a SPA. Roles preserved (Admin/Moderator/General).
- **Messaging:** RabbitMQ (replace DB polling). *Alternative:* Redis Streams for lighter footprint.
- **Sandbox:** Linux — `isolate` (IOI/Codeforces-grade) **or** `nsjail`, running inside the worker container; per-submission ephemeral execution with cgroup CPU/memory/time/pid limits, no network, read-only FS.
- **Containers:** multi-stage builds, chiseled/distroless runtime images.

---

## 3. Sandbox & Worker Redesign (highest-risk — do a spike first)

The entire `RestrictedProcess` project (Job Objects, restricted tokens, all `NativeMethods` P/Invoke) is **discarded**. Replace with a Linux sandbox.

**Recommended:** `isolate` (github.com/ioi/isolate) — purpose-built for judges, uses cgroups v2 + namespaces, gives wall/CPU time, memory, and exit-status reporting.

**Per-submission flow (new):**
1. Worker consumes a `SubmissionQueued` message from RabbitMQ.
2. Write source to a scratch dir.
3. **Compile** inside a sandbox box with a compile time/mem cap (g++, javac, python -c compile-check, csc/dotnet).
4. For each test case: **run** the binary under `isolate` with the problem's time limit, memory limit, no network, stdin = test input, capture stdout + metadata.
5. Compare output (exact / trimmed / special checker) → verdict (AC/WA/TLE/MLE/RE/CE).
6. Persist result, publish `SubmissionJudged` → API pushes to client via SignalR.

**Language toolchains baked into the worker image:** `g++`, `openjdk`, `python3`, `.NET SDK` (or mono). Each language = a small config (compile cmd, run cmd, source extension).

**Isolation hardening options (pick per threat model):**
- `isolate`/`nsjail` inside one privileged-ish worker container (simplest, strong enough for most).
- Or spawn a **sibling Docker container per submission** via mounted Docker socket (stronger isolation, heavier).
- Always: CPU/mem/pids cgroup limits, `--network none`, read-only rootfs, non-root uid, output size cap, wall-clock kill.

> ⚠️ Run this spike **before** committing to the rest — it's the part most likely to force design changes.

---

## 4. Migration Phases

### Phase 0 — Setup & spikes (de-risk)
- [ ] New solution layout (see §6). Git init, CI skeleton.
- [ ] **Spike A:** prove `isolate`/`nsjail` C++ compile+run+limits in a Linux container.
- [ ] **Spike B:** prove EF Core 10 + Npgsql against Postgres with the existing schema shape.
- [ ] Confirm .NET 10 (LTS); RabbitMQ vs Redis.

### Phase 1 — Domain & Data
- [ ] Recreate `Model` as a .NET 10 class library (entities are mostly portable; remove `System.Web`/EF6 attributes).
- [ ] New `Infrastructure` (EF Core) project: `DbContext` from current `AppContext`, port repositories/UnitOfWork (or fold into EF Core + thin services).
- [ ] **DB migration SQL Server → PostgreSQL:**
  - Regenerate schema as EF Core migrations targeting Npgsql.
  - Watch: `byte[]`→`bytea`, `Guid`→`uuid`, `DateTime`→`timestamptz`, case-sensitivity/identifier quoting, identity columns, default collations.
  - Data move (if preserving prod data): `pgloader` or export/transform/import; verify FKs and the `Submission.Content` blobs.
- [ ] ASP.NET Core Identity tables on Postgres; migrate users/roles/password hashes (Identity hashes are portable).

### Phase 2 — Backend API
- [ ] ASP.NET Core Web API project. Port controllers from `Controllers/` + `Controllers/API/` to API controllers returning DTOs (reuse existing `DTOS/`).
- [ ] Replace Ninject with built-in DI; AutoMapper → latest AutoMapper.
- [ ] Replace cookie auth with **JWT**; `[Authorize(Roles=...)]` preserved.
- [ ] Port SignalR hubs (`DataTableHub`, `StandingHub`) to SignalR Core.
- [ ] Replace WCF `Compile Worker` and Azure WebJobs `AzureCompiler` with the unified queue-based worker.
- [ ] Submission endpoint: write row + **publish to RabbitMQ** (instead of relying on worker DB-poll).
- [ ] Swap Elmah/App Insights → Serilog + OpenTelemetry.

### Phase 3 — Judge Worker
- [ ] .NET 10 Worker Service (`BackgroundService`) consuming RabbitMQ.
- [ ] Port `Compiler`/`cppCompiler` logic to Linux (g++ paths, no `.exe`, forward slashes).
- [ ] Integrate sandbox from Spike A; implement per-language configs.
- [ ] Verdict computation + result publish; idempotent/retry-safe processing.
- [ ] Horizontal scale via multiple replicas competing on the queue.

### Phase 4 — React Frontend (new build)
- [ ] Vite + React 19 + TS. Routing (React Router), data (TanStack Query), forms.
- [ ] Rebuild screens from the 52 Razor views: Home/News, Contests, Problems (with statement rendering), Submit (code editor — **Monaco** replacing TinyMCE/SyntaxHighlighter), Submissions list, **live Standings** (SignalR), Participant mgmt/CSV reg, Admin.
- [ ] Auth flow against JWT; role-gated routes.
- [ ] Replace DataTables/jQuery with React table components.

### Phase 5 — Dockerize & orchestrate
- [ ] Dockerfiles (multi-stage, minimal base) for api, worker, web.
- [ ] `docker-compose.yml`: `web`, `api`, `worker` (scalable), `postgres`, `rabbitmq`, `nginx`. Replace the existing legacy compose files.
- [ ] Healthchecks, secrets via env, volumes for Postgres.
- [ ] CI/CD: build/test/push images; run EF Core migrations on deploy.

### Phase 6 — Cutover
- [ ] Parity test vs legacy on a sample of historical submissions (same verdicts).
- [ ] Load test the judge pipeline.
- [ ] Data migration dry-run → final cutover.
- [ ] Decommission Windows services, WCF, Azure WebJobs.

---

## 5. Minimal Container Images

| Service | Build base | Runtime base | Notes |
|---|---|---|---|
| `api` | `dotnet/sdk:10.0` | `dotnet/aspnet:10.0-noble-chiseled` | distroless-style, non-root |
| `worker` | `dotnet/sdk:10.0` | `dotnet/aspnet:10.0` + toolchains | needs g++, jdk, python3, isolate; **cannot be chiseled** (needs compilers + sandbox caps) |
| `web` | `node:22` (Vite build) | `nginx:alpine` | static assets only |
| `postgres` | — | `postgres:16-alpine` | volume-backed |
| `rabbitmq` | — | `rabbitmq:3-management-alpine` | |

The worker is the one image that stays "fat" (it must contain every compiler + the sandbox); everything else gets a minimal/chiseled runtime.

---

## 6. Proposed New Solution Layout

```
src/
  TritronJudge.Domain/         # entities (from Model)
  TritronJudge.Infrastructure/ # EF Core + Npgsql, repositories, migrations
  TritronJudge.Api/            # ASP.NET Core Web API + SignalR + JWT
  TritronJudge.Worker/         # BackgroundService judge (compile+sandbox+run)
  TritronJudge.Sandbox/        # Linux sandbox abstraction (isolate/nsjail)
  TritronJudge.Contracts/      # shared DTOs + queue messages
web/                           # React 19 + Vite + TS SPA
deploy/
  docker-compose.yml
  nginx/ , Dockerfile.api , Dockerfile.worker , Dockerfile.web
```

---

## 7. Risks & Watch-outs

1. **Sandbox security (critical):** untrusted code execution. Get isolation reviewed; never run untrusted code with network or as root. This is the project's whole reason for existing — budget the most time here.
2. **SQL Server → Postgres semantics:** identifier casing, `bytea`, `uuid`, `timestamptz`, identity/sequences, collation-sensitive ordering in standings.
3. **DB-poll → queue:** ensure exactly-once / idempotent judging; handle worker crash mid-judge (visibility timeout / requeue).
4. **Frontend is a rewrite, not a port** — 52 Razor views worth of UX to rebuild; scope it explicitly.
5. **Auth model change** (cookie → JWT): token refresh, role claims, CORS for the SPA.
6. **Time/memory measurement** under containers/cgroups differs from Windows Job Objects — recalibrate limits and re-verify verdicts against known cases.
7. **Multi-language toolchain image size & reproducibility** — pin compiler versions.

---

## 8. Suggested Order of Execution

`Phase 0 spikes` → `Phase 1 (data on Postgres)` → `Phase 3 worker+sandbox` (in parallel with) `Phase 2 API` → `Phase 4 React` → `Phase 5 Docker` → `Phase 6 cutover`.

Do the **sandbox spike and the Postgres data spike first** — they carry the most uncertainty and can invalidate later assumptions.
