# Quickstart: Agenda de Contatos

This guide validates the planned feature end to end. The endpoint contract is in
[contracts/openapi.yaml](./contracts/openapi.yaml); entity rules are in [data-model.md](./data-model.md).

## Prerequisites

- Docker Desktop with Linux containers and Docker Compose v2.
- .NET 10 SDK to run backend tests locally.
- Node.js 22.12 or newer and npm to run frontend tests locally.
- A running Docker engine for Testcontainers integration tests.

## Start the application

From the repository root:

```powershell
docker compose up --build
```

Expected local URLs:

- Web application: `http://localhost:8080`
- Swagger UI with Bearer authorization: `http://localhost:8081/swagger`
- API health: `http://localhost:8081/health`

Expected readiness:

1. PostgreSQL reports healthy.
2. The API waits for PostgreSQL, applies EF Core migrations, and reports healthy.
3. The web service starts after API readiness.
4. `GET /health` returns HTTP 200.

The local Development environment may use a generated ephemeral signing key when none is
configured. Tokens issued before an API restart will then be invalid. A non-Development
environment must require an externally provided signing key; never commit production secrets.

## Validate core journeys

Use Swagger UI:

1. Register a user with `POST /api/auth/register`; retain the returned Bearer access token.
2. Select **Authorize** in Swagger and enter the token.
3. Create a contact with a name, one or more valid emails, and one or more formatted phone
   numbers using `POST /api/contacts`.
4. Try creating another contact with the same active name, email, or phone. Expect HTTP 409
   ProblemDetails identifying the conflicting field, with no partial write.
5. Try a phone with only nine digits. Expect a validation error explaining that the DDD is
   missing; the contact must not be written.
6. Create at least 11 unique contacts. `GET /api/contacts` must return at most 10 records on
   the first page; use page navigation and search by part of a name or email.
7. Update an active contact with valid values. Verify that `updatedAtUtc` changes and duplicate
   values owned by another active contact are rejected.
8. Soft-delete a contact. Verify it is absent from the active list and appears in
   `GET /api/contacts/deleted`.
9. Restore it with `POST /api/contacts/{contactId}/restore`. Verify it returns to the active
   list. If an active contact has an equivalent name, verify non-conflicting values merge into
   that contact and duplicate values are not repeated.
10. Create a second user. Verify that the second user's list, detail, update, delete, and restore
    operations cannot access the first user's contacts.
11. Send an unauthenticated request to a protected endpoint. Expect HTTP 401 ProblemDetails.

## Run automated tests

From the repository root:

```powershell
dotnet test backend/Agenda.sln
```

Integration tests must start a real PostgreSQL container and exercise primary HTTP endpoints,
active-only uniqueness, rollback on conflicts, and restore/merge behavior.

Run frontend component tests:

```powershell
Set-Location frontend
npm ci
npm run test:run
```

The frontend suite must cover the login/register flows, contact list pagination/search, and the
create/edit/delete/restore interactions with API behavior mocked at the network boundary.

## Stop local services

From the repository root:

```powershell
docker compose down
```

The named PostgreSQL volume is preserved so local records remain available on the next start.
