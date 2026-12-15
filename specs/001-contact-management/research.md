# Research: Agenda de Contatos

**Date**: 2026-12-14

This research resolves technology choices and documents design constraints for the plan. Sources
are official project or vendor documentation unless otherwise indicated.

## Decisions

### Runtime and application shape

- **Decision**: Target .NET 10 LTS, ASP.NET Core, and Vue 3 with TypeScript.
- **Rationale**: Microsoft lists .NET 8 as out of support since 2026-11-10 and .NET 10 as
  active LTS. The user confirmed .NET 10, which satisfies the project's .NET 8-or-higher
  requirement.
- **Alternatives considered**: .NET 8 per the initial stack proposal; rejected because it no
  longer receives servicing updates.

### Backend layers, writes, reads, and validation

- **Decision**: Keep four projects (`Domain`, `Application`, `Infrastructure`, `Api`).
  MediatR requests/handlers and a FluentValidation pipeline behavior live in Application.
  Infrastructure implements persistence and query ports; EF Core handles commands/writes and
  Dapper handles read queries. Mapster is the selected object mapper.
- **Rationale**: This preserves inward dependencies and the constitution's CQRS split. Mapster
  was selected over AutoMapper because it is an explicitly permitted option, its repository
  uses the MIT license, and the feature needs only straightforward DTO/command mapping.
  Validation in the MediatR pipeline keeps asynchronous application validation outside
  controller concerns; failure responses are translated to ProblemDetails at the API boundary.
- **Alternatives considered**: AutoMapper and API model validation. Neither adds user value here;
  ASP.NET's conventional validation pipeline is not the selected path because application
  requests are validated in the MediatR pipeline.

### Test assertion library licensing

- **Decision**: Use FluentAssertions 7.2.0, whose tagged release uses Apache-2.0.
- **Rationale**: The current FluentAssertions license is a non-commercial community license.
  Pinning the last selected Apache-2.0 release avoids introducing a non-commercial use
  restriction into the public technical-challenge repository while preserving the requested
  FluentAssertions API.
- **Alternatives considered**: Use the current release under its community terms; rejected
  because the repository's future use may extend beyond non-commercial evaluation.

### MediatR licensing

- **Decision**: Use MediatR 12.4.1, whose tagged release contains an Apache-2.0 license.
- **Rationale**: The current repository license file identifies RPL-1.5, while the v12.4.1 tag
  contains Apache-2.0. Pinning the requested mediator package version avoids silently adopting
  different licensing terms in a public technical-challenge repository.
- **Alternatives considered**: Taking the latest MediatR version without reviewing its package
  license; rejected pending an explicit licensing decision.

### PostgreSQL uniqueness and soft deletion

- **Decision**: Represent contact emails and phones as child rows and store normalized values.
  Add partial unique indexes scoped by `UserId` and active-state for contact `NameKey`, each
  email value, and each phone value. Mirror the parent's active state on each contact-value row
  and change parent and child state in the same transaction.
- **Rationale**: PostgreSQL partial indexes cover only rows satisfying their predicate and can
  enforce active-only uniqueness while excluding soft-deleted values. A child row needs the
  owner and active state in its own indexed table because a unique index cannot predicate on
  the parent row through a join. Database constraints remain the final race-safe guard after
  application-level conflict checks.
- **Normalization**: Trim contact names, compute an NFC + invariant uppercase key while preserving accents,
  lowercase emails, and store phone digits only. Preserve the display name; discard formatted
  phone input after normalization because the normalized digits are canonical.
- **Restore behavior**: Execute restore in one transaction. If an active contact with the same
  normalized name exists, move only non-conflicting email/phone values to that contact and mark
  the deleted source as merged into it. Otherwise, reactivate only values not already assigned
  to another active contact; reject the restore if no email and no phone remain. Unique-index
  violations caused by a concurrent write map to the corresponding field conflict and roll back.
- **Alternatives considered**: Application-only duplicate checks; rejected because simultaneous
  writes could race. A single contact row with array columns; rejected because per-value
  uniqueness and restoration filtering would be harder to enforce.

### Authentication and API contract

- **Decision**: Use ASP.NET Core Identity's password hashing/account services with a
  user-scoped JWT access token. Validate signature, issuer, audience, and expiry; identify
  ownership by the immutable user ID claim. Keep the access token in the frontend's in-memory
  Pinia auth store; omit refresh tokens from this challenge scope. In local Development only,
  permit an ephemeral process key when no signing key is supplied; non-Development startup must
  fail without an externally configured signing key.
- **Rationale**: This reuses framework password handling and standard bearer validation while
  keeping the session flow small. A browser reload requires signing in again; this is the
  explicit simplicity/security trade-off instead of persisting bearer credentials in browser
  storage. The local ephemeral key keeps `docker compose up` runnable without committing a
  signing secret, at the cost of invalidating local tokens whenever the API restarts.
- **Alternatives considered**: Storing a long-lived token in local storage or adding refresh-token
  rotation. The former increases token exposure to script injection; the latter expands scope
  without being required by the feature.
- **Production boundary**: This is a first-party challenge issuer, not a general OAuth/OIDC
  identity provider. For production or third-party clients, use a standards-compliant issuer
  instead of extending the local token endpoint.
- **Password policy**: Require at least eight characters with uppercase and lowercase letters,
  a digit, and a non-alphanumeric symbol. Enforce this in FluentValidation and configure
  Identity with the same requirements; login does not reapply registration policy.
- **API documentation**: Use Swashbuckle/Swagger UI with an HTTP Bearer security scheme. On
  .NET 9 and later, Swashbuckle is an explicit community package rather than a default template
  dependency.

### Tests, Compose, and migrations

- **Decision**: Use xUnit and Testcontainers with PostgreSQL for API integration tests; use
  FluentAssertions 7.2.0 and NSubstitute for backend tests; use Vitest and Vue Test Utils for
  frontend component tests. In Compose, gate API startup on a
  PostgreSQL health check and web startup on API health. Apply EF migrations at API startup for
  the local challenge environment.
- **Rationale**: Testcontainers supplies a real database for acceptance-critical constraints
  and endpoint tests. Compose's `service_healthy` dependency condition waits for readiness, not
  merely process start. Runtime migrations are convenient for the requested one-command local
  experience.
- **Trade-off**: Runtime migrations are limited to local/demo deployment. For production, review
  migration scripts or use a separately controlled migration bundle/job and a restricted
  application database identity.

### Frontend and optional messaging

- **Decision**: Use Vue 3, TypeScript, Vite, Pinia, Vue Router, PrimeVue, Vitest, and Vue Test
  Utils. Do not include RabbitMQ in baseline Compose or core acceptance.
- **Rationale**: The Vue testing guide recommends choosing among unit, component, and end-to-end
  tests based on behavior; component tests directly meet the requested frontend quality gate.
  RabbitMQ is not needed to satisfy contact CRUD and would add a broker, lifecycle handling,
  and failure modes contrary to the simplicity principle.
- **Optional follow-up**: Only after all core features, tests, Docker startup, and documentation
  pass, consider publishing one `ContatoCriado` event. If time remains insufficient, omit it
  without affecting completion.

## Alternatives and follow-up constraints

- No availability, throughput, or horizontal-scaling target was specified. The design is for a
  small challenge deployment and does not claim production SLOs.
- Access-token duration and password policy must be explicit configuration, not secrets committed
  to source. The implementation must document chosen defaults and avoid logging credentials or
  tokens.
- If MediatR is upgraded beyond 12.4.1, re-check the exact NuGet package license before changing
  the dependency.

## Sources

1. [Microsoft .NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)
2. [ASP.NET Core JWT bearer authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-11.0)
3. [EF Core indexes](https://learn.microsoft.com/en-us/ef/core/modeling/indexes)
4. [PostgreSQL partial indexes](https://www.postgresql.org/docs/current/indexes-partial.html)
5. [FluentValidation ASP.NET Core integration](https://docs.fluentvalidation.net/en/latest/aspnet.html)
6. [MediatR current repository license](https://raw.githubusercontent.com/LuckyPennySoftware/MediatR/main/LICENSE.md)
7. [MediatR v12.4.1 license](https://raw.githubusercontent.com/LuckyPennySoftware/MediatR/v12.4.1/LICENSE)
8. [Mapster repository and MIT license](https://github.com/MapsterMapper/Mapster)
9. [Swashbuckle with ASP.NET Core](https://learn.microsoft.com/en-us/previous-versions/aspnet/core/tutorials/getting-started-with-swashbuckle?view=aspnetcore-8.0)
10. [Testcontainers for .NET](https://dotnet.testcontainers.org/)
11. [Docker Compose startup order](https://docs.docker.com/compose/how-tos/startup-order/)
12. [EF Core migration deployment strategies](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)
13. [Vue testing guide](https://vuejs.org/guide/scaling-up/testing.html)
14. [Vitest guide](https://vitest.dev/guide/)
15. [Pinia](https://pinia.vuejs.org/)
16. [Vue Router](https://router.vuejs.org/)
17. [PrimeVue installation](https://primevue.org/installation/)
18. [ASP.NET Core Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity?view=aspnetcore-10.0)
19. [Dapper repository](https://github.com/DapperLib/Dapper)
20. [Serilog repository](https://github.com/serilog/serilog)
21. [FluentAssertions current license](https://raw.githubusercontent.com/fluentassertions/fluentassertions/main/LICENSE)
22. [FluentAssertions 7.2.0 license](https://raw.githubusercontent.com/fluentassertions/fluentassertions/7.2.0/LICENSE)
