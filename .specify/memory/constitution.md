<!--
SYNC IMPACT REPORT
==================
Version: 1.0.0 → 1.1.0
Change Type: MINOR (Technology stack clarification - Blazor and .NET 10)
Date: 2026-01-06

Modified Sections:
- Technology Stack: Updated to Blazor/.NET 10 specifics
- Added Blazor-specific component principles
- Clarified .NET 10 as target framework with C# 10+ language features

Previous Version (1.0.0):
- PRINCIPLE_1: Added "Test-Driven Development (NON-NEGOTIABLE)"
- PRINCIPLE_2: Added "Clean Code Principles"
- PRINCIPLE_3: Added "CQRS Pattern for APIs"
- PRINCIPLE_4: Added "C# Technology Standards"

Templates Requiring Updates:
✅ plan-template.md - Updated with Blazor/.NET 10 examples
✅ tasks-template.md - Added Blazor component task patterns
✅ spec-template.md - Already aligned with TDD approach

Follow-up TODOs:
- None (all critical placeholders filled)
-->

# DemoSpecKit Project Constitution

## Core Principles

### I. Test-Driven Development (NON-NEGOTIABLE)

Test-Driven Development (TDD) is the foundational discipline for all code changes:

- Tests MUST be written before implementation code
- All tests MUST be reviewed and approved by stakeholders before implementation begins
- Tests MUST fail initially (Red phase)
- Implementation proceeds only after test approval (Green phase)
- Code is refactored while keeping tests passing (Refactor phase)
- Red-Green-Refactor cycle is strictly enforced for all features

**Rationale**: TDD ensures requirements are clearly understood, testable, and verified before resources are invested in implementation. This prevents rework, reduces defects, and creates living documentation of system behavior.

### II. Clean Code Principles

All code MUST adhere to clean code principles and industry best practices:

- **Readability First**: Code is written for humans first, machines second
- **Single Responsibility**: Each class/method has one clear purpose
- **Meaningful Names**: Variables, methods, and classes have descriptive, intention-revealing names
- **Small Functions**: Methods are focused and concise (typically < 20 lines)
- **DRY Principle**: Don't Repeat Yourself - extract common logic
- **SOLID Principles**: Follow Single Responsibility, Open/Closed, Liskov Substitution, Interface Segregation, Dependency Inversion
- **No Code Smells**: Address long methods, large classes, duplicate code, magic numbers immediately
- **Self-Documenting**: Code clarity reduces need for comments; comments explain "why" not "what"

**Rationale**: Clean code reduces cognitive load, accelerates onboarding, simplifies maintenance, and prevents technical debt accumulation. Poor code quality compounds exponentially over time.

### III. CQRS Pattern for APIs

All API implementations MUST follow the Command Query Responsibility Segregation (CQRS) pattern:

- **Commands**: Operations that change state (Create, Update, Delete)
  - Return success/failure indicators
  - May return the created/modified entity ID
  - Should not return extensive query data
- **Queries**: Operations that read state (Get, List, Search)
  - Never modify state
  - Optimized for read performance
  - May use different data models than commands
- **Clear Separation**: Command and Query handlers are distinct classes
- **Validation**: Commands validate business rules; Queries validate authorization
- **Idempotency**: Commands are designed to be idempotent where appropriate

**Rationale**: CQRS provides clear separation of concerns, enables independent optimization of read and write paths, simplifies testing, and scales better as complexity grows.

### IV. C# and Blazor Technology Standards

All C# code MUST conform to modern language standards and Blazor best practices:

- **Language Version**: C# 10 or higher features and syntax required
- **Target Framework**: .NET 10 (minimum)
- **Nullable Reference Types**: Enabled project-wide to prevent null reference errors
- **File-Scoped Namespaces**: Use file-scoped namespace declarations
- **Global Usings**: Leverage global using directives for common namespaces
- **Record Types**: Use record types for DTOs and immutable data structures
- **Pattern Matching**: Utilize modern pattern matching for conditional logic
- **Init-Only Properties**: Prefer init accessors for immutable object initialization
- **Blazor Components**: Follow component-based architecture with clear separation of concerns
- **Component Lifecycle**: Properly implement OnInitialized, OnParametersSet, Dispose patterns
- **State Management**: Use cascading parameters, services, or state containers appropriately

**Rationale**: Standardizing on .NET 10 with modern C# ensures the team leverages latest language safety features, Blazor performance improvements, and maintains consistency across the codebase.

## Technology Stack

**Primary Language**: C# 10+  
**Target Framework**: .NET 10  
**Web Framework**: Blazor (Server, WebAssembly, or Hybrid)  
**Required Features**: Nullable reference types enabled, file-scoped namespaces, global usings  
**Testing Framework**: xUnit or bUnit (for Blazor components) with FluentAssertions  
**API Architecture**: CQRS pattern mandatory for all backend endpoints  
**Component Testing**: bUnit for Blazor component testing, Playwright for E2E  
**Code Quality**: Static analysis via Roslyn analyzers, StyleCop, or SonarAnalyzer  
**Dependency Injection**: Built-in .NET DI container for services and component dependencies

## Development Standards

### Code Review Requirements

- All pull requests MUST pass automated tests (100% of new tests passing)
- Code coverage MUST NOT decrease from baseline
- CQRS pattern compliance verified in API changes
- Clean code principles assessed (no unaddressed code smells)
- At least one approval from team member required

### Testing Gates

- Unit tests for all command handlers, query handlers, and domain logic
- Integration tests for API endpoints (covering CQRS contract)
- Test names follow Given_When_Then or similar descriptive pattern
- Arrange-Act-Assert structure in test bodies
- No test code in production assemblies

### Quality Gates

- Build MUST succeed with zero warnings
- All Roslyn analyzer rules enforced (or explicitly suppressed with justification)
- No TODO comments in committed code without linked issue
- XML documentation required for public APIs

## Governance

This constitution supersedes all other development practices and standards. All team members MUST:

- Verify compliance with Core Principles during code reviews
- Raise constitutional violations immediately
- Propose amendments through documented RFC process

### Amendment Procedure

1. Propose amendment with rationale and impact analysis
2. Team review and discussion (minimum 3 business days)
3. Approval requires consensus or 2/3 majority vote
4. Update constitution version (MAJOR for principle changes, MINOR for additions, PATCH for clarifications)
5. Communicate changes to all stakeholders
6. Update dependent templates and documentation

### Versioning Policy

- **MAJOR**: Backward-incompatible principle removals or redefinitions
- **MINOR**: New principles added or material guidance expansions
- **PATCH**: Clarifications, wording improvements, non-semantic refinements

### Compliance Review

- Quarterly review of adherence to constitution
- Metrics tracked: TDD compliance rate, CQRS pattern adoption, clean code violations
- Non-compliance requires corrective action plan

**Version**: 1.1.0 | **Ratified**: 2026-01-06 | **Last Amended**: 2026-01-06
