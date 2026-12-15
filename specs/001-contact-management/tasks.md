---
description: "Implementation tasks for Agenda de Contatos"
---

# Tasks: Agenda de Contatos

**Input**: Design documents from `specs/001-contact-management/`

**Prerequisites**: `plan.md`, `spec.md`, `research.md`, `data-model.md`, `contracts/openapi.yaml`, `quickstart.md`

**Tests**: Tests are included because the project constitution requires unit coverage for business rules and validators, real-database integration coverage for primary endpoints, frontend component tests, and at least 70% backend coverage.

**Organization**: Tasks are grouped by the five prioritized user stories. RabbitMQ is an optional stretch goal after core completion.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel with other ready tasks because it uses separate files and has no incomplete dependency.
- **[Story]**: User-story label (`US1` to `US5`); setup, foundational, polish, and optional cross-cutting tasks have no story label unless explicitly tied to a story.
- Every task includes the target file path(s).

## Phase 1: Setup

**Purpose**: Initialize the backend and frontend project layouts, toolchain, and test projects.

- [X] T001 Create `backend/Agenda.sln` and the `Agenda.Domain`, `Agenda.Application`, `Agenda.Infrastructure`, and `Agenda.Api` projects targeting `net10.0`; set references so Domain has no project dependency, Application references Domain, Infrastructure references Domain and Application, and Api references Application and Infrastructure in `backend/Agenda.sln` and the four `.csproj` files.
- [X] T002 [P] Scaffold the Vue 3 + TypeScript + Vite application and its entry point in `frontend/package.json`, `frontend/index.html`, `frontend/src/main.ts`, `frontend/src/App.vue`, `frontend/tsconfig.json`, and `frontend/vite.config.ts`.
- [X] T003 [P] Configure consistent C# and TypeScript formatting defaults in `.editorconfig` and `backend/Directory.Build.props`, including nullable reference types and implicit usings for backend projects.
- [X] T004 Create `backend/tests/Agenda.UnitTests/Agenda.UnitTests.csproj` and `backend/tests/Agenda.IntegrationTests/Agenda.IntegrationTests.csproj`; reference the applicable backend projects and add xUnit, FluentAssertions 7.2.0, NSubstitute, Testcontainers for PostgreSQL, ASP.NET Core test-host support, and coverage collection.
- [X] T005 Add Vue Router, Pinia, PrimeVue, Vitest, and Vue Test Utils to `frontend/package.json`; define `dev`, `build`, and one-shot `test:run` scripts and commit the resulting `frontend/package-lock.json`.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Build shared architecture, persistence, API, test, and deployment infrastructure required by every story.

**Checkpoint**: Do not start user-story implementation until the foundational API and database can start, validate requests, and run integration tests.

- [X] T006 [P] Register MediatR 12.4.1, FluentValidation validators and pipeline behavior, and Mapster configuration through `backend/src/Agenda.Application/DependencyInjection.cs`, `backend/src/Agenda.Application/Common/Behaviors/ValidationBehavior.cs`, and `backend/src/Agenda.Application/Common/Mapping/MapsterConfiguration.cs`.
- [X] T007 [P] Create the shared ASP.NET Core Identity user type and `AgendaDbContext` in `backend/src/Agenda.Infrastructure/Identity/ApplicationUser.cs` and `backend/src/Agenda.Infrastructure/Persistence/AgendaDbContext.cs`; apply the data-model rules verbatim: `Id` is “Primary key; immutable owner identifier used by contact ownership and JWT subject claim”, `Email` is “Required valid email; display value”, `NormalizedEmail` is “Required; invariant uppercase normalization for account lookup; unique”, the password credential is “Identity-managed” and “Hash only; never returned or logged”, and `CreatedAtUtc` is “Set on registration”.
- [X] T008 Configure the Npgsql EF Core provider, connection options, migration discovery, the initial Identity schema migration, and API-startup migration extension in `backend/src/Agenda.Infrastructure/DependencyInjection.cs`, `backend/src/Agenda.Infrastructure/Persistence/Migrations/`, `backend/src/Agenda.Api/Configuration/DatabaseMigrationExtensions.cs`, and `backend/src/Agenda.Api/Program.cs`.
- [X] T009 Add the PostgreSQL Dapper connection factory and its Infrastructure registration in `backend/src/Agenda.Infrastructure/Persistence/DapperConnectionFactory.cs` and `backend/src/Agenda.Infrastructure/DependencyInjection.cs`; keep query execution and SQL inside Infrastructure.
- [X] T010 Define the authenticated-user application port and API JWT bearer configuration in `backend/src/Agenda.Application/Common/ICurrentUser.cs`, `backend/src/Agenda.Api/Authentication/CurrentUser.cs`, `backend/src/Agenda.Api/Configuration/AuthenticationRegistration.cs`, and `backend/src/Agenda.Api/Program.cs`; validate signature, issuer, audience, and expiry and derive ownership from the immutable user-ID claim.
- [X] T011 Add centralized RFC 7807 ProblemDetails handling for FluentValidation failures, not-found results, conflicts, and unexpected exceptions in `backend/src/Agenda.Api/Errors/ProblemDetailsExceptionHandler.cs` and `backend/src/Agenda.Api/Program.cs`; never serialize stack traces, SQL details, or credentials.
- [X] T012 Configure Serilog structured request and application logging in `backend/src/Agenda.Api/Configuration/LoggingRegistration.cs` and `backend/src/Agenda.Api/Program.cs`; exclude passwords, bearer tokens, and unnecessary contact data from log properties.
- [X] T013 Configure Swagger/OpenAPI with the HTTP Bearer JWT security scheme and an unauthenticated readiness endpoint in `backend/src/Agenda.Api/Configuration/OpenApiRegistration.cs`, `backend/src/Agenda.Api/Health/ReadinessHealthCheck.cs`, and `backend/src/Agenda.Api/Program.cs`.
- [ ] T014 Create the shared integration-test host and PostgreSQL Testcontainers fixture in `backend/tests/Agenda.IntegrationTests/Infrastructure/AgendaApiFactory.cs` and `backend/tests/Agenda.IntegrationTests/Infrastructure/PostgresFixture.cs`; apply migrations to the real container before endpoint tests run.
- [X] T015 Create `backend/src/Agenda.Api/Dockerfile`, `frontend/Dockerfile`, `.dockerignore`, and root `docker-compose.yml` with only `api`, `web`, and `postgres`; use PostgreSQL health checks and `service_healthy` dependencies, wire API startup migrations, expose the documented local ports, and persist PostgreSQL data in a named volume.
- [X] T016 [P] Create the shared typed HTTP client and ProblemDetails parsing in `frontend/src/services/httpClient.ts`; allow the auth store to provide an in-memory bearer token and surface API validation/conflict messages without duplicating domain rules.

**Checkpoint**: All user stories depend on this phase. Development configuration may use an ephemeral JWT signing key; non-Development configuration must require an externally supplied key.

---

## Phase 3: User Story 1 - Criar conta e autenticar (Priority: P1)

**Goal**: Let a person register and sign in with email/password, receive a user-scoped JWT, and reject unauthenticated access.

**Independent Test**: Register a new account, sign in with valid credentials, verify the token identifies that account, and verify invalid credentials or a missing/invalid token are rejected.

### Tests for User Story 1

- [X] T017 [P] [US1] Add unit tests for registration and login validators in `backend/tests/Agenda.UnitTests/Application/Authentication/AuthenticationValidatorTests.cs`, covering required/valid email, required password, and non-disclosing validation behavior.
- [ ] T018 [P] [US1] Add PostgreSQL-backed endpoint tests for account registration, normalized-email uniqueness, successful login, invalid credentials, token subject, and unauthorized access in `backend/tests/Agenda.IntegrationTests/Authentication/AuthenticationEndpointTests.cs`.
- [X] T019 [P] [US1] Add Vue component tests for registration, login, validation feedback, in-memory token state, and protected-route behavior in `frontend/tests/auth/AuthViews.spec.ts`.

### Implementation for User Story 1

- [X] T020 [US1] Implement `RegisterUserCommand`, `LoginUserCommand`, handlers, validators, and the `IIdentityAuthService`/`IAccessTokenService` ports in `backend/src/Agenda.Application/Authentication/RegisterUserCommand.cs`, `backend/src/Agenda.Application/Authentication/RegisterUserHandler.cs`, `backend/src/Agenda.Application/Authentication/RegisterUserValidator.cs`, `backend/src/Agenda.Application/Authentication/LoginUserCommand.cs`, `backend/src/Agenda.Application/Authentication/LoginUserHandler.cs`, `backend/src/Agenda.Application/Authentication/LoginUserValidator.cs`, `backend/src/Agenda.Application/Authentication/IIdentityAuthService.cs`, and `backend/src/Agenda.Application/Authentication/IAccessTokenService.cs`; keep user lookup and token signing behind application ports.
- [X] T021 [US1] Implement Identity account creation and password verification in `backend/src/Agenda.Infrastructure/Identity/IdentityAuthService.cs`; normalize account email, enforce unique `NormalizedEmail`, store password hashes only, and set `CreatedAtUtc` on registration.
- [X] T022 [US1] Implement configurable JWT issuance in `backend/src/Agenda.Infrastructure/Authentication/JwtTokenService.cs` and `backend/src/Agenda.Infrastructure/Authentication/JwtOptions.cs`; include the immutable user ID as subject, validate issuer/audience/expiry, omit refresh tokens, allow an ephemeral key only in Development, and require an external signing key elsewhere.
- [X] T023 [US1] Expose `POST /api/auth/register` and `POST /api/auth/login` with the documented 201/200, 400, 401, and 409 responses in `backend/src/Agenda.Api/Controllers/AuthController.cs`; update `specs/001-contact-management/contracts/openapi.yaml` to match runtime behavior.
- [X] T024 [US1] Implement the in-memory Pinia auth store, registration/login views, and protected routes in `frontend/src/stores/authStore.ts`, `frontend/src/views/RegisterView.vue`, `frontend/src/views/LoginView.vue`, and `frontend/src/router/index.ts`; do not persist bearer tokens in browser storage.

**Checkpoint**: Account creation and login work independently; unauthenticated requests are denied and identity claims are available to later contact stories.

---

## Phase 4: User Story 2 - Cadastrar contatos válidos (Priority: P1)

**Goal**: Create a user's contact with normalized name, email, and phone collections while rejecting active name/email/phone conflicts atomically.

**Independent Test**: Submit a valid create request and verify its normalized response; try duplicate values and invalid input and verify a clear error with no partial write.

### Tests for User Story 2

- [X] T025 [P] [US2] Add Domain creation tests in `backend/tests/Agenda.UnitTests/Domain/Contacts/ContactCreationTests.cs` for name trimming/length, case-insensitive accent-sensitive name uniqueness keys, email normalization, accepted phone formatting, and 10/11-digit phone rules.
- [X] T026 [P] [US2] Add `CreateContactValidator` unit tests in `backend/tests/Agenda.UnitTests/Application/Contacts/CreateContactValidatorTests.cs`, covering required name, one-or-more values, invalid email, unsupported phone characters, and missing DDD.
- [ ] T027 [P] [US2] Add real-PostgreSQL tests for `POST /api/contacts` in `backend/tests/Agenda.IntegrationTests/Contacts/CreateContactEndpointTests.cs`; verify normalized values, user scoping, duplicate name/email/phone responses, rollback/no partial writes, and unchanged state after a rejected request.
- [X] T028 [P] [US2] Add `ContactForm` component tests for dynamic email/phone entries, server validation messages, and create success in `frontend/tests/contacts/ContactForm.spec.ts`.

### Implementation for User Story 2

- [X] T029 [US2] Implement the `Contact` aggregate and creation invariants in `backend/src/Agenda.Domain/Contacts/Contact.cs`: `Id` is “Primary key”, `UserId` is “Required owner; references `UserAccount.Id`”, `Name` is “Required; trim leading/trailing whitespace; 3-100 characters”, `NameKey` is “Persisted key: Unicode NFC and invariant uppercase; accents remain significant”, `CreatedAtUtc` is “Set at initial creation; preserved through delete/restore” and `UpdatedAtUtc` is “Set on create and every successful edit, delete, restore, or merge”.
- [X] T030 [P] [US2] Implement `ContactEmail` and `ContactPhone` entities in `backend/src/Agenda.Domain/Contacts/ContactEmail.cs` and `backend/src/Agenda.Domain/Contacts/ContactPhone.cs`; each `Id` is “Primary key”, `NormalizedEmail` is “Required; trim and lowercase; valid email format”, `Digits` is “Required; digits only; exactly 10 or 11 digits”, `ContactId` is a “Required contact relationship”, `UserId` is a “Denormalized owner key for scoped uniqueness”, and `IsActive` “Mirrors whether the owning contact participates in active uniqueness”. Accept only parentheses, hyphen, and spaces as phone formatting characters.
- [X] T031 [US2] Map contact and value entities and create the initial contact migration in `backend/src/Agenda.Infrastructure/Persistence/Configurations/ContactConfiguration.cs`, `backend/src/Agenda.Infrastructure/Persistence/Configurations/ContactEmailConfiguration.cs`, `backend/src/Agenda.Infrastructure/Persistence/Configurations/ContactPhoneConfiguration.cs`, and `backend/src/Agenda.Infrastructure/Persistence/Migrations/`; add partial unique indexes `Contact(UserId, NameKey) where DeletedAtUtc IS NULL AND MergedIntoContactId IS NULL`, `ContactEmail(UserId, NormalizedEmail) where IsActive = true`, and `ContactPhone(UserId, Digits) where IsActive = true`, plus owner-safe composite foreign keys.
- [X] T032 [US2] Implement `CreateContactCommand`, its validator, handler, and `IContactCommandRepository` in `backend/src/Agenda.Application/Contacts/CreateContactCommand.cs`, `backend/src/Agenda.Application/Contacts/CreateContactValidator.cs`, `backend/src/Agenda.Application/Contacts/CreateContactHandler.cs`, and `backend/src/Agenda.Application/Contacts/IContactCommandRepository.cs`; enforce `Name` “Required; trim leading/trailing whitespace; 3-100 characters”, `NormalizedEmail` “Required; trim and lowercase; valid email format”, and `Digits` “Required; digits only; exactly 10 or 11 digits”, accepting only parentheses, hyphen, and spaces as phone formatting.
- [X] T033 [US2] Implement the EF Core create repository in `backend/src/Agenda.Infrastructure/Contacts/ContactCommandRepository.cs`; check active conflicts by authenticated `UserId`, save contact and child values in one transaction, and translate concurrent unique-index violations to field-specific conflicts.
- [X] T034 [US2] Implement the authenticated `POST /api/contacts` endpoint in `backend/src/Agenda.Api/Controllers/CreateContactController.cs` with 201, 400, 401, and 409 responses; update `specs/001-contact-management/contracts/openapi.yaml` and keep controllers free of business rules.
- [X] T035 [US2] Implement the reusable multi-value `ContactForm`, create view, and initial typed contacts API client in `frontend/src/components/ContactForm.vue`, `frontend/src/views/NewContactView.vue`, `frontend/src/router/index.ts`, and `frontend/src/services/contactsApi.ts`; implement the create request in the client and treat backend validation as authoritative.

**Checkpoint**: A user can create a normalized contact; conflicts identify the field and leave no partial data.

---

## Phase 5: User Story 3 - Consultar, pesquisar e paginar contatos (Priority: P1)

**Goal**: Display the authenticated user's active contacts with deterministic sorting, ten-item pages, and name/email substring search.

**Independent Test**: Create more than ten contacts, verify page boundaries and sort order, search by part of a name and email, and confirm another user sees none of them.

### Tests for User Story 3

- [X] T036 [P] [US3] Add unit tests for `ContactPageQueryValidator` and `GetContactByIdQueryValidator` in `backend/tests/Agenda.UnitTests/Application/Contacts/ContactPageQueryValidatorTests.cs` and `backend/tests/Agenda.UnitTests/Application/Contacts/GetContactByIdQueryValidatorTests.cs`; cover page >= 1, page size 1-10, `sortBy` values `name`/`createdAt`, `sortDirection` values `asc`/`desc`, and rejection of an empty contact ID.
- [ ] T037 [P] [US3] Add real-PostgreSQL tests for list/detail endpoints in `backend/tests/Agenda.IntegrationTests/Contacts/ReadContactsEndpointTests.cs`, covering 11+ records, user isolation, active-only filtering, partial name/email search, stable sorting, and page metadata.
- [X] T038 [P] [US3] Add component tests for loading, empty, error, search, sorting, and pagination states in `frontend/tests/contacts/ContactListView.spec.ts`.

### Implementation for User Story 3

- [X] T039 [US3] Implement `GetContactsQuery`, `GetContactsHandler`, `GetContactByIdQuery`, `GetContactByIdHandler`, page response models, `IContactReadRepository`, and their validators in `backend/src/Agenda.Application/Contacts/Queries/GetContactsQuery.cs`, `backend/src/Agenda.Application/Contacts/Queries/GetContactsHandler.cs`, `backend/src/Agenda.Application/Contacts/Queries/GetContactByIdQuery.cs`, `backend/src/Agenda.Application/Contacts/Queries/GetContactByIdHandler.cs`, `backend/src/Agenda.Application/Contacts/Queries/ContactPageResponse.cs`, `backend/src/Agenda.Application/Contacts/Queries/IContactReadRepository.cs`, `backend/src/Agenda.Application/Contacts/Queries/ContactPageQueryValidator.cs`, and `backend/src/Agenda.Application/Contacts/Queries/GetContactByIdQueryValidator.cs`; enforce page >= 1, page size 1-10, `sortBy` values `name`/`createdAt`, `sortDirection` values `asc`/`desc`, default page size 10, default name-ascending sort, and a non-empty contact ID.
- [X] T040 [US3] Implement `IContactReadRepository` with Dapper in `backend/src/Agenda.Infrastructure/Contacts/Queries/ContactReadRepository.cs`; scope every query to the authenticated user, search contact names and all email values by substring, exclude deleted/merged contacts, and apply deterministic ordering plus paging.
- [X] T041 [US3] Implement authenticated list and detail GET routes in `backend/src/Agenda.Api/Controllers/ContactsReadController.cs` with 10-item default pages, allowed sorting, and opaque 404 behavior for another user's ID; update `specs/001-contact-management/contracts/openapi.yaml`.
- [X] T042 [US3] Implement the PrimeVue contact table, search field, sort controls, paginator, and loading/empty/error states in `frontend/src/views/ContactListView.vue`, `frontend/src/stores/contactsStore.ts`, and `frontend/src/services/contactsApi.ts`; add list/detail client methods and keep filtering and ordering behavior server-authoritative.
- [X] T043 [US3] Wire the contacts route and create-contact navigation into `frontend/src/router/index.ts` and `frontend/src/views/ContactListView.vue`; verify page size stays at most 10 and search resets pagination.

**Checkpoint**: Authenticated users can independently browse, search, sort, and page through only their active contacts.

---

## Phase 6: User Story 4 - Editar dados de contatos (Priority: P2)

**Goal**: Replace a contact's name and email/phone collections while preserving active uniqueness and updating its modification timestamp.

**Independent Test**: Edit an owned active contact, verify the returned values and updated timestamp, then attempt a conflicting value and verify no data changed.

### Tests for User Story 4

- [X] T044 [P] [US4] Add Domain and validator tests for contact replacement in `backend/tests/Agenda.UnitTests/Domain/Contacts/ContactUpdateTests.cs` and `backend/tests/Agenda.UnitTests/Application/Contacts/UpdateContactValidatorTests.cs`; assert the data-model rule “A contact created or edited by the user must have at least one email and one phone”, reject an empty route contact ID, and verify every successful edit updates `UpdatedAtUtc`.
- [ ] T045 [P] [US4] Add real-PostgreSQL tests for `PUT /api/contacts/{contactId}` in `backend/tests/Agenda.IntegrationTests/Contacts/UpdateContactEndpointTests.cs`; verify self-owned values are not conflicts, other active contacts' values are conflicts, failures roll back, and other users receive 404.
- [X] T046 [P] [US4] Add component tests for loading contact values into edit mode, replacing email/phone collections, and rendering server conflicts in `frontend/tests/contacts/ContactEditView.spec.ts`.

### Implementation for User Story 4

- [X] T047 [US4] Implement `UpdateContactCommand`, its FluentValidation validator, and handler in `backend/src/Agenda.Application/Contacts/UpdateContactCommand.cs`, `backend/src/Agenda.Application/Contacts/UpdateContactValidator.cs`, and `backend/src/Agenda.Application/Contacts/UpdateContactHandler.cs`; enforce the data-model rule “A contact created or edited by the user must have at least one email and one phone” and reject an empty route contact ID.
- [X] T048 [US4] Implement the Domain replacement operation in `backend/src/Agenda.Domain/Contacts/Contact.cs`; trim and validate the 3-100-character name, preserve accent-sensitive/case-insensitive `NameKey`, enforce at least one email and phone, replace value collections atomically, and enforce `UpdatedAtUtc` is “Set on create and every successful edit, delete, restore, or merge”.
- [X] T049 [US4] Implement owner-scoped EF Core replacement in `backend/src/Agenda.Infrastructure/Contacts/ContactUpdateRepository.cs`; exclude the current contact from duplicate checks, preserve child ownership, and roll back all changes when a name/email/phone conflict occurs.
- [X] T050 [US4] Implement `PUT /api/contacts/{contactId}` in `backend/src/Agenda.Api/Controllers/UpdateContactController.cs` with 200, 400, 401, 404, and 409 ProblemDetails responses; update `specs/001-contact-management/contracts/openapi.yaml`.
- [X] T051 [US4] Implement `ContactEditView` using the reusable form and add the edit action to the contact list in `frontend/src/views/EditContactView.vue`, `frontend/src/components/ContactForm.vue`, `frontend/src/views/ContactListView.vue`, and `frontend/src/services/contactsApi.ts`; load through the detail client method and save through the update client method.

**Checkpoint**: Editing preserves contact ownership, active uniqueness, and timestamps; conflict failures leave stored data unchanged.

---

## Phase 7: User Story 5 - Excluir e restaurar contatos (Priority: P2)

**Goal**: Soft-delete a contact, release its active uniqueness values, and restore it or merge non-conflicting values into an active same-name contact.

**Independent Test**: Delete a contact, verify it disappears from the active list and its values can be reused, then restore it; verify same-name merge succeeds when no source values can transfer and no-same-name restoration is rejected when no value remains.

### Tests for User Story 5

- [X] T052 [P] [US5] Add Domain lifecycle and application validator tests in `backend/tests/Agenda.UnitTests/Domain/Contacts/ContactLifecycleTests.cs`, `backend/tests/Agenda.UnitTests/Application/Contacts/DeleteContactValidatorTests.cs`, `backend/tests/Agenda.UnitTests/Application/Contacts/RestoreContactValidatorTests.cs`, and `backend/tests/Agenda.UnitTests/Application/Contacts/GetDeletedContactsQueryValidatorTests.cs`; cover soft delete, same-name merge with zero transferable values, one remaining value category being sufficient without a same-name target, non-conflicting value filtering, timestamps, merged-source non-restorability, rejection of empty restoration without a same-name target, page constraints, and rejection of empty contact IDs.
- [ ] T053 [P] [US5] Add real-PostgreSQL tests for delete/list/restore in `backend/tests/Agenda.IntegrationTests/Contacts/RestoreContactEndpointTests.cs`; verify deletion frees active indexes, restore keeps only unassigned values, same-name restore succeeds even when no source values can be transferred, empty restoration without a same-name target rolls back, and foreign users cannot operate on the source contact.
- [X] T054 [P] [US5] Add component tests for delete confirmation, deleted-contact listing, restore success/merge feedback, and restore conflict feedback in `frontend/tests/contacts/ContactLifecycle.spec.ts`.

### Implementation for User Story 5

- [X] T055 [US5] Implement delete/restore commands, handlers, FluentValidation validators, the deleted-contact query handler/validator, and repository contracts in `backend/src/Agenda.Application/Contacts/DeleteContactCommand.cs`, `backend/src/Agenda.Application/Contacts/DeleteContactHandler.cs`, `backend/src/Agenda.Application/Contacts/DeleteContactValidator.cs`, `backend/src/Agenda.Application/Contacts/RestoreContactCommand.cs`, `backend/src/Agenda.Application/Contacts/RestoreContactHandler.cs`, `backend/src/Agenda.Application/Contacts/RestoreContactValidator.cs`, `backend/src/Agenda.Application/Contacts/GetDeletedContactsQuery.cs`, `backend/src/Agenda.Application/Contacts/GetDeletedContactsHandler.cs`, `backend/src/Agenda.Application/Contacts/GetDeletedContactsQueryValidator.cs`, `backend/src/Agenda.Application/Contacts/IContactLifecycleRepository.cs`, and `backend/src/Agenda.Application/Contacts/IDeletedContactReadRepository.cs`; reject empty contact IDs, and enforce at least one retained value only when restoring without an active same-name target.
- [X] T056 [US5] Implement `SoftDelete` and `Restore` transitions in `backend/src/Agenda.Domain/Contacts/Contact.cs`; `DeletedAtUtc` is “Null means active; non-null means soft-deleted or merged” and `MergedIntoContactId` is “Set when restoring into an already-active contact with the same `NameKey`; source remains inactive and is no longer restorable”; preserve `CreatedAtUtc` and enforce `UpdatedAtUtc` is “Set on create and every successful edit, delete, restore, or merge”.
- [X] T057 [US5] Implement transactional delete and restore operations in `backend/src/Agenda.Infrastructure/Contacts/ContactLifecycleRepository.cs`; synchronize child `IsActive`, move only values not assigned to another active contact, keep conflicting values inactive, reject an empty restoration only when no active same-name target exists, and map database conflicts without exposing SQL details.
- [X] T058 [US5] Implement `IDeletedContactReadRepository` with Dapper in `backend/src/Agenda.Infrastructure/Contacts/Queries/DeletedContactReadRepository.cs`; serve `GetDeletedContactsHandler` from `backend/src/Agenda.Application/Contacts/GetDeletedContactsHandler.cs`, return only the authenticated user's deleted and not-merged contacts with paging, and validate through `GetDeletedContactsQueryValidator`.
- [X] T059 [US5] Implement `DELETE /api/contacts/{contactId}`, `GET /api/contacts/deleted`, and `POST /api/contacts/{contactId}/restore` in `backend/src/Agenda.Api/Controllers/ContactLifecycleController.cs`; return documented 204/200/404/409 responses and update `specs/001-contact-management/contracts/openapi.yaml`.
- [X] T060 [US5] Implement delete confirmation, deleted-contact browsing, and restore actions in `frontend/src/components/ContactDeleteAction.vue`, `frontend/src/views/ContactListView.vue`, `frontend/src/views/DeletedContactsView.vue`, `frontend/src/router/index.ts`, and `frontend/src/services/contactsApi.ts`; wire the delete action into each active-list row, add delete/restore client methods, and refresh active/deleted lists after success.

**Checkpoint**: Deleted contacts are hidden and release active unique values; restoration is atomic, merges by normalized name, and never creates duplicate active values.

---

## Phase 8: Polish & Cross-Cutting Concerns

**Purpose**: Close documentation, coverage, security, and one-command delivery gaps across all core stories.

- [X] T061 [P] Document architecture, key decisions, trade-offs, licensing-pinned dependencies, local test commands, Docker Compose startup/migrations, and the optional RabbitMQ scope in root `README.md`.
- [ ] T062 Generate backend coverage from `backend/tests/Agenda.UnitTests/` and `backend/tests/Agenda.IntegrationTests/`; add focused tests in the relevant test files until backend line coverage reaches at least 70%, and record the coverage command/result in `README.md`.
- [X] T063 Run `npm run test:run` from `frontend/` and fix component-test failures in the corresponding `frontend/tests/` files without duplicating backend business rules.
- [ ] T064 Execute every scenario in `specs/001-contact-management/quickstart.md`, including `docker compose up --build`, migrations, health readiness, auth, CRUD, pagination/search, duplicate rollback, isolation, delete, and restore; fix the relevant files and verify `docker compose down` preserves the named volume.
- [X] T065 Verify production JWT signing keys are required externally, no secrets are committed, Serilog excludes credentials/tokens, and error responses expose no internals in `backend/src/Agenda.Api/`, `backend/src/Agenda.Infrastructure/`, and root `docker-compose.yml`.

**Checkpoint**: All five stories, required tests, README, and one-command local startup pass before optional messaging work begins.

**Validation blocker**: Testcontainers and full Compose/Quickstart execution remain pending because the Docker daemon is unavailable at `npipe://./pipe/docker_engine`. Integration-test sources compile, and `docker compose config` passes, but neither establishes that migrations or PostgreSQL queries run correctly.

---

## Optional Stretch: RabbitMQ `ContatoCriado` (Only After Core Completion)

**Gate**: Skip all tasks below if any core story, required test, 70% coverage target, documentation, or Docker Compose validation remains incomplete.

- [ ] T066 [US2] Add RabbitMQ service health/configuration to root `docker-compose.yml` and `backend/src/Agenda.Api/Configuration/RabbitMqRegistration.cs` only after the core checkpoint passes; keep credentials externally configured and do not make RabbitMQ a prerequisite for the baseline application.
- [ ] T067 [US2] Add a transactional outbox record, its EF migration, and the `ContatoCriado` publisher in `backend/src/Agenda.Domain/Events/ContatoCriado.cs`, `backend/src/Agenda.Infrastructure/Outbox/OutboxMessage.cs`, `backend/src/Agenda.Infrastructure/Outbox/OutboxDispatcher.cs`, and `backend/src/Agenda.Infrastructure/Persistence/Migrations/`; publish a stable event ID, contact ID, owner ID, and creation time only after the create transaction commits.
- [ ] T068 [US2] Add the `Testcontainers.RabbitMq` test dependency and RabbitMQ-backed integration tests in `backend/tests/Agenda.IntegrationTests/Agenda.IntegrationTests.csproj` and `backend/tests/Agenda.IntegrationTests/Outbox/ContatoCriadoPublisherTests.cs`; verify one logical event on success, no event for a rolled-back create, and identifiable idempotent retry delivery.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: T001, T002, and T003 can start immediately; T004 follows T001 and T005 follows T002.
- **Foundational (Phase 2)**: Starts after the relevant project setup. T006 and T007 can start in parallel; the remaining tasks build on those shared layers. This phase blocks every user story.
- **User Stories (Phase 3+)**: All stories require Phase 2. Story order follows the spec priorities and shared data/UI dependencies.
- **Polish (Phase 8)**: Requires all five core stories.
- **RabbitMQ stretch**: Requires the Phase 8 core checkpoint; may be omitted without failing the feature.

### User Story Dependencies

- **US1 (P1)**: Starts after Phase 2. Provides account registration, sign-in, and user identity.
- **US2 (P1)**: Depends on US1 for authenticated ownership; establishes the contact aggregate and active uniqueness.
- **US3 (P1)**: Depends on US2 for persisted contact data; supplies list/detail workflows needed by edit and lifecycle UI.
- **US4 (P2)**: Depends on US3 for list/detail navigation and the reusable contact form.
- **US5 (P2)**: Depends on US3 and US4 because its list actions and restore UX integrate with the shared contact screens.

### Within Each User Story

- Unit, integration, and component tests are separate files and can be authored in parallel; implement behavior only after the relevant tests exist.
- Domain rules and validators are implemented before persistence handlers and API endpoints.
- API endpoints stay thin and map application outcomes to the documented ProblemDetails/OpenAPI contract.
- Complete the independent-test checkpoint before advancing to the next story.

### Parallel Opportunities

- Setup: T002 and T003 can run while T001 is created; T004 and T005 follow their respective project scaffolds.
- Foundation: T006 and T007 are separate Application/Infrastructure work; T016 is independent frontend work after T005.
- Story test tasks marked `[P]` use separate unit, integration, or frontend test files.
- Story 4 and Story 5 share contact lifecycle/UI surfaces and are kept sequential in this plan to avoid conflicting edits.
- RabbitMQ work is sequential and strictly optional.

## Parallel Examples

### User Story 1

```text
Task T017: Authentication validator unit tests
Task T018: PostgreSQL authentication endpoint tests
Task T019: Vue auth component tests
```

### User Story 2

```text
Task T025: Contact creation Domain tests
Task T026: CreateContactValidator tests
Task T027: PostgreSQL create endpoint tests
Task T028: ContactForm component tests
```

### User Story 3

```text
Task T036: List query validator tests
Task T037: PostgreSQL Dapper read endpoint tests
Task T038: Contact list component tests
```

### User Story 4

```text
Task T044: Update Domain and validator tests
Task T045: PostgreSQL update endpoint tests
Task T046: Edit component tests
```

### User Story 5

```text
Task T052: Contact lifecycle Domain tests
Task T053: PostgreSQL delete/restore endpoint tests
Task T054: Lifecycle component tests
```

## Implementation Strategy

### MVP First

The smallest useful agenda MVP is **US1 + US2 + US3**: account access, contact creation, and a searchable/paginated list. US1 alone validates authentication but does not yet deliver the core agenda value.

1. Complete Setup and Foundational phases.
2. Implement US1 and verify account/token behavior.
3. Implement US2 and US3, then validate a complete create-and-find journey.
4. Stop at the MVP checkpoint and demonstrate the core agenda before adding edit and recovery flows.

### Incremental Delivery

1. Setup + Foundation → runnable authenticated API and frontend shell.
2. US1 → account creation and authentication.
3. US2 + US3 → usable contact agenda MVP.
4. US4 → maintain contact data.
5. US5 → safe deletion and restoration.
6. Polish → coverage, Compose, security configuration, and documentation.
7. Optional RabbitMQ → only if all core acceptance gates are complete and time remains.

## Notes

- Every checkbox task follows `- [ ] T### [P?] [US#?] Description with file path`.
- `[P]` is limited to tasks in distinct files with satisfied dependencies.
- Test coverage and tests are required by the project constitution even though the generic task template marks tests optional.
- Keep commits small and semantic (`feat:`, `fix:`, `test:`, `chore:`); do not commit secrets.
