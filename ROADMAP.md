# C# Microservices Roadmap

> A phased, production-oriented roadmap for designing, building, and operating a microservices platform on .NET / C#.
>
> **Stack baseline:** .NET 8 (LTS), ASP.NET Core, C# 12. Adjust versions as newer LTS releases land.

---

## Table of Contents

1. [Guiding Principles](#guiding-principles)
2. [Phase 0 — Foundations & Prerequisites](#phase-0--foundations--prerequisites)
3. [Phase 1 — First Service (Walking Skeleton)](#phase-1--first-service-walking-skeleton)
4. [Phase 2 — Data & Persistence](#phase-2--data--persistence)
5. [Phase 3 — Inter-Service Communication](#phase-3--inter-service-communication)
6. [Phase 4 — Cross-Cutting Concerns](#phase-4--cross-cutting-concerns)
7. [Phase 5 — Containerization & Orchestration](#phase-5--containerization--orchestration)
8. [Phase 6 — Observability](#phase-6--observability)
9. [Phase 7 — Resilience & Scaling](#phase-7--resilience--scaling)
10. [Phase 8 — Security Hardening](#phase-8--security-hardening)
11. [Phase 9 — CI/CD & Delivery](#phase-9--cicd--delivery)
12. [Phase 10 — Advanced Patterns](#phase-10--advanced-patterns)
13. [Technology Cheat Sheet](#technology-cheat-sheet)
14. [Milestone Checklist](#milestone-checklist)

---

## Guiding Principles

- **Single Responsibility per service** — each service owns one bounded context (DDD).
- **Database-per-service** — no shared databases; services communicate via APIs/events.
- **Decentralized governance** — teams own their services end-to-end (build, run, on-call).
- **Design for failure** — assume the network, dependencies, and nodes will fail.
- **Automate everything** — build, test, deploy, and infra are code.
- **Observability first** — you cannot operate what you cannot see.
- **Start as a modular monolith if unsure** — extract services only when a boundary is proven.

---

## Phase 0 — Foundations & Prerequisites

**Goal:** Solid C# and architectural footing before splitting anything apart.

| Area | What to learn / decide |
|------|------------------------|
| Language | C# 12 — async/await, records, pattern matching, nullable reference types, `IAsyncEnumerable` |
| Runtime | .NET 8 generic host, dependency injection, `IConfiguration`, `IOptions<T>`, hosted services |
| Web | ASP.NET Core Minimal APIs **and** Controllers; middleware pipeline |
| Architecture | Domain-Driven Design, bounded contexts, Clean / Hexagonal architecture |
| Tooling | `dotnet` CLI, Git, Docker Desktop, an IDE (VS / Rider / VS Code) |

**Deliverable:** A reference solution layout you will reuse for every service.

```
src/
  Service.Api/            # HTTP entry point (Minimal API / Controllers)
  Service.Application/    # use cases, CQRS handlers, DTOs
  Service.Domain/         # entities, value objects, domain events
  Service.Infrastructure/ # EF Core, messaging, external clients
tests/
  Service.UnitTests/
  Service.IntegrationTests/
```

---

## Phase 1 — First Service (Walking Skeleton)

**Goal:** One deployable service that proves the end-to-end path.

- [ ] Scaffold with `dotnet new webapi` (or Minimal API).
- [ ] Implement a thin vertical slice: one endpoint → handler → repository → DB.
- [ ] Add health checks: `AddHealthChecks()` exposing `/health/live` and `/health/ready`.
- [ ] Add OpenAPI/Swagger (Swashbuckle or built-in OpenAPI).
- [ ] Structured logging with Serilog.
- [ ] Containerize with a multi-stage `Dockerfile`.

**Patterns to adopt early:**
- **CQRS** with MediatR (or a hand-rolled mediator) to separate reads/writes.
- **FluentValidation** for request validation.
- **Result/Problem Details** (`ProblemDetails`, RFC 7807) for consistent errors.

---

## Phase 2 — Data & Persistence

**Goal:** Each service owns its data.

- **EF Core** for relational stores (PostgreSQL / SQL Server); migrations checked into source.
- **Dapper** for hot read paths needing raw SQL performance.
- **Database-per-service** — never let two services share a schema.
- **Repository + Unit of Work** only where it adds value; EF's `DbContext` is already a UoW.
- **Outbox pattern** for reliable event publishing (write event + state in one transaction).
- Choose the right store per workload: PostgreSQL (default), Redis (cache), MongoDB (document), etc.

---

## Phase 3 — Inter-Service Communication

**Goal:** Let services talk without tight coupling.

### Synchronous
- **REST / HTTP** via `HttpClientFactory` + typed clients.
- **gRPC** for low-latency internal service-to-service calls (`Grpc.AspNetCore`).

### Asynchronous (preferred for decoupling)
- **Message broker:** RabbitMQ, Azure Service Bus, or Kafka.
- **MassTransit** or **NServiceBus** as the .NET messaging abstraction.
- Patterns: **Publish/Subscribe**, **Event-Driven Architecture**, **Sagas** for distributed workflows.

> Rule of thumb: queries can be synchronous; commands that span services should be asynchronous and eventual.

---

## Phase 4 — Cross-Cutting Concerns

**Goal:** Solve shared problems once, consistently.

- **API Gateway** — YARP (Yet Another Reverse Proxy) or Ocelot for routing, aggregation, rate limiting.
- **Configuration** — centralized config (Azure App Configuration / Consul / env vars); secrets in a vault.
- **Service Discovery** — Consul, Kubernetes DNS, or platform-native.
- **Idempotency** — idempotency keys on write endpoints.
- **Correlation IDs** — propagate a trace/correlation id across every hop.

---

## Phase 5 — Containerization & Orchestration

**Goal:** Reproducible packaging and scheduling.

- [ ] Multi-stage **Dockerfiles** (`mcr.microsoft.com/dotnet/sdk` → `aspnet` runtime).
- [ ] **docker-compose** for local multi-service dev.
- [ ] **Kubernetes** for production: Deployments, Services, Ingress, ConfigMaps, Secrets, HPA.
- [ ] **Helm** charts or **Kustomize** for environment overlays.
- [ ] Consider **.NET Aspire** for opinionated local orchestration + service defaults.

---

## Phase 6 — Observability

**Goal:** Logs, metrics, and traces for every request.

| Pillar | Tooling |
|--------|---------|
| Logs | Serilog → Seq / Elasticsearch / Loki |
| Metrics | `System.Diagnostics.Metrics` / Prometheus → Grafana |
| Tracing | **OpenTelemetry** for .NET → Jaeger / Tempo / Zipkin |

- Standardize on **OpenTelemetry** (`OpenTelemetry.Extensions.Hosting`) for unified traces + metrics.
- Dashboards and alerts per service SLO (latency, error rate, saturation).

---

## Phase 7 — Resilience & Scaling

**Goal:** Survive partial failure gracefully.

- **Polly** (or `Microsoft.Extensions.Http.Resilience`) — retries, circuit breakers, timeouts, bulkheads, fallbacks.
- **Rate limiting** — built-in ASP.NET Core rate limiter middleware.
- **Caching** — `IDistributedCache` (Redis), output caching, response caching.
- **Horizontal scaling** — stateless services + Kubernetes HPA driven by CPU/RPS/queue depth.
- **Graceful shutdown** — honor `IHostApplicationLifetime` and drain in-flight requests.

---

## Phase 8 — Security Hardening

**Goal:** Defense in depth.

- **AuthN/AuthZ** — OAuth 2.0 / OpenID Connect via **IdentityServer (Duende)**, Keycloak, or Azure AD.
- **JWT** bearer tokens; validate audience, issuer, lifetime, signature.
- **mTLS** between internal services (service mesh: Istio / Linkerd, or platform-native).
- **Secrets** — Azure Key Vault / HashiCorp Vault; never in source or images.
- **Input validation & output encoding**; enforce HTTPS/HSTS.
- **Least privilege** for service identities and DB accounts.

---

## Phase 9 — CI/CD & Delivery

**Goal:** Fast, safe, repeatable releases.

- [ ] Pipeline (GitHub Actions / Azure DevOps / GitLab CI): restore → build → test → scan → containerize → push → deploy.
- [ ] Automated tests: unit, integration (**Testcontainers** for real deps), contract tests (**Pact**).
- [ ] Static analysis & security scanning (SonarQube, Trivy, Dependabot).
- [ ] **GitOps** with Argo CD / Flux for declarative deploys.
- [ ] Progressive delivery: blue/green or canary; feature flags for decoupling deploy from release.

---

## Phase 10 — Advanced Patterns

**Goal:** Scale the architecture and the organization.

- **Saga / Process Manager** — orchestrate long-running distributed transactions.
- **Event Sourcing** + **CQRS read models** — when audit/replay matters (e.g. Marten, EventStoreDB).
- **Backend-for-Frontend (BFF)** — tailor APIs per client.
- **Strangler Fig** — incrementally migrate a monolith to services.
- **Service Mesh** — offload mTLS, retries, and traffic shaping to the infra layer.
- **Multi-tenancy & data partitioning** strategies.

---

## Technology Cheat Sheet

| Concern | Recommended (.NET) |
|---------|--------------------|
| Web framework | ASP.NET Core (Minimal APIs / Controllers) |
| Mediator / CQRS | MediatR |
| Validation | FluentValidation |
| ORM | EF Core (+ Dapper for hot paths) |
| Messaging | MassTransit + RabbitMQ / Azure Service Bus / Kafka |
| RPC | gRPC |
| API Gateway | YARP / Ocelot |
| Resilience | Polly / Microsoft.Extensions.Http.Resilience |
| Logging | Serilog |
| Telemetry | OpenTelemetry |
| Auth | Duende IdentityServer / Keycloak + JWT |
| Caching | Redis via IDistributedCache |
| Containers | Docker + Kubernetes + Helm |
| Local orchestration | .NET Aspire / docker-compose |
| Testing | xUnit, Testcontainers, Pact, WireMock.Net |
| CI/CD | GitHub Actions / Azure DevOps + Argo CD |

---

## Milestone Checklist

- [ ] **M1 — Skeleton:** One containerized service with health checks, logging, and Swagger.
- [ ] **M2 — Data:** Service owns its database with migrations and the outbox pattern.
- [ ] **M3 — Comms:** Two services communicating sync (gRPC/REST) and async (broker).
- [ ] **M4 — Gateway:** API gateway routing to services with auth at the edge.
- [ ] **M5 — Observability:** Centralized logs, metrics, and distributed tracing.
- [ ] **M6 — Resilience:** Retries, circuit breakers, and caching in place.
- [ ] **M7 — Pipeline:** Full CI/CD with automated tests deploying to Kubernetes.
- [ ] **M8 — Production:** SLOs, alerting, autoscaling, and on-call runbooks.

---

*Roadmap is iterative — don't build all phases up front. Ship the walking skeleton, then layer capabilities as real requirements demand them.*
