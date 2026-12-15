# Data Model: Agenda de Contatos

## Entities

### UserAccount

The authenticated owner of a personal agenda. Persist the account with ASP.NET Core Identity
services in Infrastructure; no password or password-hash field is exposed through Domain
contact models or API responses.

| Field | Type | Rules |
|---|---|---|
| `Id` | UUID | Primary key; immutable owner identifier used by contact ownership and JWT subject claim |
| `Email` | string | Required valid email; display value |
| `NormalizedEmail` | string | Required; invariant uppercase normalization for account lookup; unique |
| Password credential | Identity-managed | Hash only; never returned or logged |
| `CreatedAtUtc` | timestamp with time zone | Set on registration |

### Contact

An owned contact with a single display name, zero or more email values, zero or more phone
values, and an active/deleted/merged lifecycle. A contact created or edited by the user must
have at least one email and one phone. Restoring without an active same-name target requires
at least one non-conflicting email or phone. Restoring into an active same-name target may
transfer no values: the target remains active with its existing values, and the source becomes
merged and inactive.

| Field | Type | Rules |
|---|---|---|
| `Id` | UUID | Primary key |
| `UserId` | UUID | Required owner; references `UserAccount.Id` |
| `Name` | string | Required; trim leading/trailing whitespace; 3-100 characters |
| `NameKey` | string | Persisted key: Unicode NFC and invariant uppercase; accents remain significant |
| `CreatedAtUtc` | timestamp with time zone | Set at initial creation; preserved through delete/restore |
| `UpdatedAtUtc` | timestamp with time zone | Set on create and every successful edit, delete, restore, or merge |
| `DeletedAtUtc` | timestamp with time zone, nullable | Null means active; non-null means soft-deleted or merged |
| `MergedIntoContactId` | UUID, nullable | Set when restoring into an already-active contact with the same `NameKey`; source remains inactive and is no longer restorable |

### ContactEmail

One email address belonging to a contact.

| Field | Type | Rules |
|---|---|---|
| `Id` | UUID | Primary key |
| `UserId` | UUID | Denormalized owner key for scoped uniqueness |
| `ContactId` | UUID | Required contact relationship |
| `NormalizedEmail` | string | Required; trim and lowercase; valid email format |
| `IsActive` | boolean | Mirrors whether the owning contact participates in active uniqueness |

### ContactPhone

One Brazilian phone number belonging to a contact.

| Field | Type | Rules |
|---|---|---|
| `Id` | UUID | Primary key |
| `UserId` | UUID | Denormalized owner key for scoped uniqueness |
| `ContactId` | UUID | Required contact relationship |
| `Digits` | string | Required; digits only; exactly 10 or 11 digits |
| `IsActive` | boolean | Mirrors whether the owning contact participates in active uniqueness |

## Relationships

- One `UserAccount` owns zero or more `Contact` records.
- One `Contact` has zero or more `ContactEmail` and `ContactPhone` records while deleted or
  merged; create/edit require at least one of each.
- A merged source contact references one active target contact through
  `MergedIntoContactId`. The source stays inactive, and the target remains the single visible
  contact.

## Invariants and indexes

- Active contact names are unique per user using `NameKey`; comparison ignores case and preserves
  accents. Use a deterministic exact collation for the persisted key.
- Each normalized email and each phone digit string can be assigned to only one active contact
  per user. Repeating the same value inside one contact is also rejected/deduplicated.
- Deleted and merged source contacts do not occupy active name/email/phone uniqueness keys.
- PostgreSQL partial unique indexes enforce these invariants at the database boundary:
  - `Contact(UserId, NameKey)` where `DeletedAtUtc IS NULL AND MergedIntoContactId IS NULL`.
  - `ContactEmail(UserId, NormalizedEmail)` where `IsActive = true`.
  - `ContactPhone(UserId, Digits)` where `IsActive = true`.
- Contact and child-value state changes occur in one database transaction. Application checks
  provide clear errors; unique indexes protect against concurrent requests.
- Foreign keys must prevent a contact or value row from being assigned to a different owner.

## Lifecycle

1. **Create**: Normalize name/email/phone values; validate all fields; check active uniqueness;
   create contact and active child rows in one transaction. Created and updated timestamps are
   equal at creation.
2. **Edit**: Replace name and value collections; validate the contact's minimums and uniqueness;
   update `UpdatedAtUtc`. Any duplicate conflict leaves all persisted values unchanged.
3. **Soft delete**: Set `DeletedAtUtc`, set child `IsActive` to false, and update
   `UpdatedAtUtc`. The contact no longer appears in active queries and releases its uniqueness
   values.
4. **Restore without same-name active contact**: Exclude values already owned by another active
   contact, then reactivate the remaining values. Reject if both value collections would be
   empty; otherwise clear `DeletedAtUtc` and update `UpdatedAtUtc`.
5. **Restore with same-name active contact**: Move only values not already assigned to another
   active contact onto the matching contact, preserving its own values. Keep conflicting values
   inactive on the deleted source. Set the source's `MergedIntoContactId`, keep it inactive, and
   update the active target's `UpdatedAtUtc`. Complete the merge even if no value can be moved;
   the active target retains its existing values and the source is no longer active/restorable.
   The operation is atomic.

## Read models

Dapper read queries return API-oriented projections rather than tracked EF entities:

- Active contact page: contact data plus email/phone collections, filtered by owner, optional
  name/email substring, and stable selected sort.
- Deleted contact page: deleted, not merged records for the owner, for restoration selection.
- Contact detail: one active contact and its values for editing.
- Account lookup and write checks remain behind application ports; controllers do not query
  persistence directly.
