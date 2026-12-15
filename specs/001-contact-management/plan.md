# Implementation Plan: Agenda de Contatos

**Branch**: `001-contact-management` | **Date**: 2026-12-14 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `specs/001-contact-management/spec.md` and technology choices supplied by the user.

## Summary

Deliver a personal contact agenda with account registration and JWT authentication, contact
creation, search, pagination, editing, soft deletion, and restoration. The backend will use
ASP.NET Core .NET 10 LTS with Clean Architecture, MediatR CQRS, EF Core writes, Dapper reads, and
PostgreSQL. The frontend will use Vue 3, TypeScript, Vite, Pinia, Vue Router, and PrimeVue.
The deployment target is Docker Compose with API, web, and PostgreSQL services. RabbitMQ and
the `ContatoCriado` event are explicitly optional and must not delay or expand the core feature.

## Technical Context

**Language/Version**: C# / .NET 10 LTS; TypeScript with Vue 3

**Primary Dependencies**: ASP.NET Core, MediatR 12.4.1, EF Core, Dapper, FluentValidation
pipeline behavior, Mapster, Serilog, Swashbuckle/Swagger OpenAPI with Bearer authentication;
Vue 3, TypeScript, Vite, Pinia, Vue Router, PrimeVue

**Storage**: PostgreSQL

**Testing**: xUnit, FluentAssertions 7.2.0, NSubstitute, Testcontainers for backend unit/integration
tests; Vitest for frontend component tests

**Target Platform**: Linux containers via Docker Compose; modern desktop/mobile web browsers

**Project Type**: Full-stack web application with ASP.NET Core API and Vue SPA

**Performance Goals**: No formal service-level target is specified. The first contact page
contains at most 10 records; search and pagination must return consistent user-visible results.

**Constraints**: Clean Architecture dependencies point inward; EF Core handles writes and Dapper
handles reads; JWT protects agenda operations; all inputs are validated; errors use RFC 7807
ProblemDetails; migrations are applied during API startup; RabbitMQ is optional and deferred
until all core stories and tests are complete.

**Scale/Scope**: Challenge-sized personal agendas with multiple isolated user accounts; no
sharing, contact groups, import/export, or photos. No deployment availability or horizontal
scaling target is specified.

**Version Decision**: The user selected .NET 10 LTS after review of Microsoft's support
policy: .NET 8 reached end of support on 2026-11-10, while .NET 10 is active LTS. .NET 10
satisfies the project's .NET 8-or-higher requirement.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle | Gate | Status |
|---|---|---|
| Clean Architecture and inward dependencies | Domain, Application, Infrastructure, and Api are separate; business rules stay out of controllers and Infrastructure | PASS |
| Project patterns and CQRS | MediatR handlers and DI; EF Core writes; Dapper reads; persistence abstractions do not leak outward | PASS |
| Quality and tests | Unit tests for business rules/validators; Testcontainers integration tests for primary endpoints; backend coverage target >=70%; Vue component tests | PASS |
| Validation and error contracts | FluentValidation pipeline; RFC 7807 responses without internal details | PASS |
| Operability | Structured Serilog logs, health endpoint, bearer-documented Swagger, Compose for api/web/postgres, startup migrations | PASS |
| Component-based frontend | Small reusable Vue 3 / PrimeVue components; no duplicated business rules | PASS |
| Simplicity and scope | RabbitMQ is optional and excluded from the core delivery gate; no unrequested product capabilities | PASS |
| Documentation and workflow | README documents decisions, trade-offs, and local/Compose run instructions; semantic small commits | PASS |

No constitution violations are identified. The optional broker is not required for feature
acceptance and is gated behind completion of all core stories, tests, and operational checks.

**Post-design review**: PASS. The data model keeps Active-only indexes in PostgreSQL, state
changes transactional, read models behind Dapper in Infrastructure, and business validation in
Domain/Application. Compose includes only the three required services; token signing secrets
are external in non-Development environments. No principle requires a waiver.

## Project Structure

### Documentation (this feature)

```text
specs/001-contact-management/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── openapi.yaml
└── tasks.md
```

### Source Code (repository root)

```text
backend/
├── Agenda.sln
├── src/
│   ├── Agenda.Domain/
│   ├── Agenda.Application/
│   ├── Agenda.Infrastructure/
│   └── Agenda.Api/
└── tests/
    ├── Agenda.UnitTests/
    └── Agenda.IntegrationTests/

frontend/
├── src/
│   ├── components/
│   ├── views/
│   ├── router/
│   ├── stores/
│   ├── services/
│   └── types/
└── tests/

docker-compose.yml
README.md
```

**Structure Decision**: Use one solution with four backend projects matching the constitution,
separate unit and integration test projects, and one Vue SPA. API contracts and design artifacts
remain in the feature directory. Docker Compose orchestrates API, web, and PostgreSQL; no
RabbitMQ service is included in the baseline structure.
