# Domain Entities & Business Invariants

> **Note for Downstream Forks:** Replace this file with your application's domain entities, ownership model, and business invariants (sourced from `docs/prd.md`) rather than editing the shared `.agents/rules/*.md` files.

## 1. Core Identity & Platform Entities (`App.Data.Entities`)

- **`User` (`IAuditable`):**
  - Stores local credentials (`Email`, `NormalizedEmail`, `Username`, `NormalizedUsername`, `PasswordHash`), `IsAdmin` privilege flag (granted automatically to the first registered user), and optional external OIDC identity (`ExternalProvider`, `ExternalSubjectId`).
  - Persists user-level UI preferences in `ThemeSettings` (JSON up to 4000 chars) via `AccountController` (`/api/account/theme`).
- **`UserInvite` (`IAuditable`):**
  - Stores single-use, expiring, SHA-256 hashed invitation tokens (`inv_...` prefix, `TokenPrefix`, `TokenHash`, optional `Email`/`NormalizedEmail`, `ExpiresAt`, `RedeemedAt`, `RedeemedByUserId`, `RevokedAt`) created by Admin users via `/api/account/invites`.
  - Controls account onboarding when `Authentication:Registration:Mode` is `FirstUserOnly` (Production default) or `InviteOnly`.
- **`PersonalAccessToken` (`IAuditable`):**
  - Stores SHA-256 hashed API/MCP tokens (`pat_...` prefix, `TokenPrefix`, `TokenHash`, `ExpiresAt`, `RevokedAt`, `LastUsedAt`) scoped to `UserId`.
  - Authenticated by `PersonalAccessTokenAuthenticationHandler` for `/api/mcp` Streamable HTTP MCP endpoints.

## 2. Starter Reference Slice (`TodoItem`)

- **`TodoItem` (`IAuditable`):**
  - Minimal owner-scoped sample vertical slice (`Title`, `Description`, `IsCompleted`, `OwnerId`).
  - Ownership is strictly enforced in `TodoService`: queries filter by `OwnerId == userId`, and single-item operations throw `ForbiddenException` when accessed by another user.
  - Exposed over REST (`TodosController` at `/api/todos`) and MCP (`TodoMcpTools` at `/api/mcp`).
