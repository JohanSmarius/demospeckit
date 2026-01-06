# Implementation Plan: [FEATURE]

**Branch**: `[###-feature-name]` | **Date**: [DATE] | **Spec**: [link]
**Input**: Feature specification from `/specs/[###-feature-name]/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/commands/plan.md` for the execution workflow.

## Summary

[Extract from feature spec: primary requirement + technical approach from research]

## Technical Context

<!--
  ACTION REQUIRED: Replace the content in this section with the technical details
  for the project. The structure here is presented in advisory capacity to guide
  the iteration process.
-->

**Language/Version**: [e.g., C# 10+ with .NET 10, TypeScript 5.0 or NEEDS CLARIFICATION]  
**Primary Dependencies**: [e.g., Blazor Server/WebAssembly, MediatR (for CQRS), Entity Framework Core, bUnit or NEEDS CLARIFICATION]  
**Storage**: [if applicable, e.g., SQL Server, PostgreSQL, Redis or N/A]  
**Testing**: [e.g., xUnit + bUnit (Blazor components), FluentAssertions, Playwright (E2E) or NEEDS CLARIFICATION]  
**Target Platform**: [e.g., .NET 10, Blazor Server, Blazor WebAssembly, Blazor Hybrid or NEEDS CLARIFICATION]
**Project Type**: [single/web/mobile - determines source structure]  
**Performance Goals**: [domain-specific, e.g., 1000 req/s, <100ms component render, 60 fps or NEEDS CLARIFICATION]  
**Constraints**: [domain-specific, e.g., <200ms p95, <500MB memory, CQRS mandatory, SSR required or NEEDS CLARIFICATION]  
**Scale/Scope**: [domain-specific, e.g., 10k concurrent users, 1M LOC, 50 components or NEEDS CLARIFICATION]

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

**Constitution Principles Compliance**:
- [ ] **TDD**: Tests written and approved before implementation starts (bUnit for components)
- [ ] **Clean Code**: SOLID principles, meaningful names, single responsibility applied
- [ ] **CQRS**: Commands and Queries separated (if backend/API feature)
- [ ] **C# 10+/.NET 10**: Using file-scoped namespaces, nullable reference types enabled, modern language features
- [ ] **Blazor Best Practices**: Component lifecycle properly managed, cascading parameters used appropriately

[Additional gates determined based on constitution file]

## Project Structure

### Documentation (this feature)

```text
specs/[###-feature]/
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output (/speckit.plan command)
├── data-model.md        # Phase 1 output (/speckit.plan command)
├── quickstart.md        # Phase 1 output (/speckit.plan command)
├── contracts/           # Phase 1 output (/speckit.plan command)
└── tasks.md             # Phase 2 output (/speckit.tasks command - NOT created by /speckit.plan)
```

### Source Code (repository root)
<!--
  ACTION REQUIRED: Replace the placeholder tree below with the concrete layout
  for this feature. Delete unused options and expand the chosen structure with
  real paths (e.g., apps/admin, packages/something). The delivered plan must
  not include Option labels.
-->

```text
# [REMOVE IF UNUSED] Option 1: Single C# project (DEFAULT for C# projects)
src/
├── Commands/           # CQRS Command handlers
├── Queries/            # CQRS Query handlers
├── Models/             # Domain entities
├── Services/           # Business logic services
└── Infrastructure/     # Data access, external dependencies

tests/
├── Unit/               # Unit tests for handlers, services
├── Integration/        # Integration tests for APIs, database
└── Contract/           # Contract tests for external dependencies

# [REMOVE IF UNUSED] Option 2: Blazor Server Application
src/
├── Components/         # Blazor components (Pages/, Shared/, Layout/)
├── Commands/           # CQRS Command handlers
├── Queries/            # CQRS Query handlers
├── Models/             # Domain entities
├── Services/           # Business logic services
└── Infrastructure/     # Data access, external dependencies

tests/
├── Unit/               # Unit tests for handlers, services
├── ComponentTests/     # bUnit tests for Blazor components
├── Integration/        # Integration tests for APIs, database
└── E2E/                # Playwright end-to-end tests

# [REMOVE IF UNUSED] Option 3: Blazor WebAssembly with Backend API
Client/                 # Blazor WebAssembly project
├── Components/
│   ├── Pages/
│   ├── Shared/
│   └── Layout/
├── Services/           # HTTP client services
└── wwwroot/

Server/                 # ASP.NET Core API project
├── Commands/           # CQRS handlers
├── Queries/
├── Controllers/
├── Models/
└── Infrastructure/

Shared/                 # Shared DTOs and contracts
└── Models/

tests/
├── Client.Tests/       # bUnit tests for components
├── Server.UnitTests/   # Backend unit tests
├── Server.IntegrationTests/
└── E2E.Tests/          # Full app E2E tests

# [REMOVE IF UNUSED] Option 4: Multi-project solution (larger C# applications)
src/
├── [Project].Domain/       # Core domain entities, interfaces
├── [Project].Application/  # CQRS handlers, business logic
├── [Project].Infrastructure/ # Data access, external services
├── [Project].Web/          # Blazor application or API
└── [Project].Shared/       # Shared models, DTOs

tests/
├── [Project].UnitTests/
├── [Project].ComponentTests/  # If Blazor
├── [Project].IntegrationTests/
└── [Project].E2ETests/
```

**Structure Decision**: [Document the selected structure and reference the real
directories captured above]

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| [e.g., 4th project] | [current need] | [why 3 projects insufficient] |
| [e.g., Repository pattern] | [specific problem] | [why direct DB access insufficient] |
