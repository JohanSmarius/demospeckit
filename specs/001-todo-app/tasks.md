# Tasks: Basic Todo Application

**Feature Branch**: `001-todo-app`  
**Input**: Design documents from `/specs/001-todo-app/`  
**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/cqrs-contracts.md

**Tests**: Following TDD principles per constitution - tests written and approved BEFORE implementation.

**Organization**: Tasks organized by user story (P1-P4) to enable independent implementation and testing.

---

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (US1, US2, US3, US4)
- All paths are relative to repository root

---

## Phase 1: Setup (Project Initialization)

**Purpose**: Initialize Blazor WebAssembly project with required dependencies and structure

- [X] T001 Create solution structure: `dotnet new sln -n TodoApp`
- [X] T002 Create Blazor WebAssembly project in TodoApp/ with .NET 10
- [X] T003 Create test projects: TodoApp.UnitTests, TodoApp.ComponentTests, TodoApp.E2ETests in tests/
- [X] T004 [P] Add NuGet packages: MediatR 12.4.0, Blazored.LocalStorage 4.5.0 to TodoApp/
- [X] T005 [P] Add test packages: bUnit 1.28.9, FluentAssertions 6.12.0, Moq 4.20.70, Microsoft.Playwright 1.45.0
- [X] T006 Configure TodoApp.csproj: Enable nullable reference types, C# latest, TreatWarningsAsErrors
- [X] T007 [P] Create folder structure: Commands/, Queries/, Handlers/, Models/, Services/, Exceptions/ in TodoApp/
- [ ] T008 [P] Install Playwright browsers for E2E testing: `pwsh playwright.ps1 install`
- [X] T009 Configure MediatR and Blazored.LocalStorage in Program.cs

---

## Phase 2: Foundational (Core Infrastructure - BLOCKS All User Stories)

**Purpose**: Core models, exceptions, validation, and services needed by ALL user stories

**⚠️ CRITICAL**: All user stories depend on this phase - must complete first

- [X] T010 [P] Create TodoItem record model in TodoApp/Models/TodoItem.cs with Id, Description, IsComplete, CreatedAt
- [X] T011 [P] Create ValidationException in TodoApp/Exceptions/ValidationException.cs
- [X] T012 [P] Create NotFoundException in TodoApp/Exceptions/NotFoundException.cs
- [X] T013 [P] Create StorageException in TodoApp/Exceptions/StorageException.cs
- [X] T014 [P] Create TodoItemValidator static class in TodoApp/Models/TodoItemValidator.cs with description validation
- [X] T015 Create StorageSyncService in TodoApp/Services/StorageSyncService.cs for cross-tab synchronization

**Checkpoint**: Foundation ready - user story implementation can now begin

---

## Phase 3: User Story 1 - Add Todo Item (Priority: P1) 🎯 MVP

**Goal**: Users can create new todo items. This is the minimum viable product - without adding todos, no other features have value.

**Independent Test**: Open app, type a description, click Add, verify todo appears in list marked as incomplete.

### Tests for User Story 1 (TDD - REQUIRED) ✅

> **CRITICAL: Write and get approval for these tests BEFORE implementation tasks**

- [X] T016 [P] [US1] Unit test: AddTodoCommandHandler_ValidDescription_ReturnsTodoId in tests/TodoApp.UnitTests/Handlers/AddTodoCommandHandlerTests.cs
- [X] T017 [P] [US1] Unit test: AddTodoCommandHandler_EmptyDescription_ThrowsValidationException in tests/TodoApp.UnitTests/Handlers/AddTodoCommandHandlerTests.cs
- [X] T018 [P] [US1] Unit test: AddTodoCommandHandler_DescriptionTooLong_ThrowsValidationException in tests/TodoApp.UnitTests/Handlers/AddTodoCommandHandlerTests.cs
- [X] T019 [P] [US1] Unit test: AddTodoCommandHandler_TrimsWhitespace in tests/TodoApp.UnitTests/Handlers/AddTodoCommandHandlerTests.cs
- [X] T020 [P] [US1] Unit test: GetAllTodosQueryHandler_ReturnsEmptyList_WhenNoTodos in tests/TodoApp.UnitTests/Handlers/GetAllTodosQueryHandlerTests.cs
- [X] T021 [P] [US1] Unit test: GetAllTodosQueryHandler_ReturnsTodosSortedByNewest in tests/TodoApp.UnitTests/Handlers/GetAllTodosQueryHandlerTests.cs
- [X] T022 [P] [US1] bUnit test: TodoInput_ValidDescription_CallsAddCommand in tests/TodoApp.ComponentTests/Components/TodoInputTests.cs
- [X] T023 [P] [US1] bUnit test: TodoInput_EmptyDescription_ShowsErrorMessage in tests/TodoApp.ComponentTests/Components/TodoInputTests.cs
- [X] T024 [P] [US1] bUnit test: TodoInput_ClearsInputAfterAdd in tests/TodoApp.ComponentTests/Components/TodoInputTests.cs
- [X] T025 [P] [US1] bUnit test: TodoList_DisplaysAllTodos in tests/TodoApp.ComponentTests/Components/TodoListTests.cs
- [X] T026 [P] [US1] bUnit test: TodoList_DisplaysEmptyStateWhenNoTodos in tests/TodoApp.ComponentTests/Components/TodoListTests.cs

### Implementation for User Story 1

> **GATE: Tests above MUST be approved and failing before proceeding**

- [X] T027 [P] [US1] Create AddTodoCommand record in TodoApp/Commands/AddTodoCommand.cs with Description property
- [X] T028 [P] [US1] Create GetAllTodosQuery record in TodoApp/Queries/GetAllTodosQuery.cs
- [X] T029 [US1] Implement AddTodoCommandHandler in TodoApp/Handlers/AddTodoCommandHandler.cs (validates, creates, persists)
- [X] T030 [US1] Implement GetAllTodosQueryHandler in TodoApp/Handlers/GetAllTodosQueryHandler.cs (reads, sorts by CreatedAt desc)
- [X] T031 [P] [US1] Create TodoInput.razor component in TodoApp/Components/Shared/ with input and Add button
- [X] T032 [P] [US1] Create TodoList.razor component in TodoApp/Components/Shared/ to display all todos
- [X] T033 [US1] Update Index.razor page in TodoApp/Components/Pages/ to use TodoInput and TodoList components
- [X] T034 [US1] Implement OnInitializedAsync in TodoList.razor to load todos via GetAllTodosQuery
- [X] T035 [US1] Wire TodoInput button click to dispatch AddTodoCommand via MediatR
- [X] T036 [US1] Implement error handling and validation message display in TodoInput.razor
- [X] T037 [US1] Add CSS styling for todo list layout in TodoApp/wwwroot/css/app.css
- [X] T038 [US1] Subscribe to storage events in TodoList.razor for cross-tab sync
- [X] T039 [US1] Implement IDisposable in TodoList.razor to unsubscribe from storage events
- [X] T040 [US1] Verify all US1 tests pass (Green phase)
- [X] T041 [US1] Refactor for clean code principles (Extract methods, improve naming)

**Checkpoint**: User Story 1 complete - app can add and display todos. This is a functional MVP!

---

## Phase 4: User Story 2 - Complete/Uncomplete Todo (Priority: P2)

**Goal**: Users can mark todos complete/incomplete with visual feedback. Combined with US1, creates a fully functional basic todo app.

**Independent Test**: Create todo using US1 functionality, click checkbox to complete (verify strikethrough), uncheck to mark incomplete.

### Tests for User Story 2 (TDD - REQUIRED) ✅

- [X] T042 [P] [US2] Unit test: CompleteTodoCommandHandler_ExistingTodo_UpdatesCompletionStatus in tests/TodoApp.UnitTests/Handlers/CompleteTodoCommandHandlerTests.cs
- [X] T043 [P] [US2] Unit test: CompleteTodoCommandHandler_NonExistentTodo_ThrowsNotFoundException in tests/TodoApp.UnitTests/Handlers/CompleteTodoCommandHandlerTests.cs
- [X] T044 [P] [US2] Unit test: CompleteTodoCommandHandler_ToggleComplete_UpdatesIsCompleteProperty in tests/TodoApp.UnitTests/Handlers/CompleteTodoCommandHandlerTests.cs
- [X] T045 [P] [US2] bUnit test: TodoItem_DisplaysCheckboxUnchecked_WhenIncomplete in tests/TodoApp.ComponentTests/Components/TodoItemTests.cs
- [X] T046 [P] [US2] bUnit test: TodoItem_DisplaysCheckboxChecked_WhenComplete in tests/TodoApp.ComponentTests/Components/TodoItemTests.cs
- [X] T047 [P] [US2] bUnit test: TodoItem_AppliesStrikethrough_WhenComplete in tests/TodoApp.ComponentTests/Components/TodoItemTests.cs
- [X] T048 [P] [US2] bUnit test: TodoItem_CheckboxClick_CallsCompleteTodoCommand in tests/TodoApp.ComponentTests/Components/TodoItemTests.cs

### Implementation for User Story 2

> **GATE: Tests above MUST be approved and failing before proceeding**

- [X] T049 [P] [US2] Create CompleteTodoCommand record in TodoApp/Commands/CompleteTodoCommand.cs with Id and IsComplete properties
- [X] T050 [US2] Implement CompleteTodoCommandHandler in TodoApp/Handlers/CompleteTodoCommandHandler.cs (finds todo, updates status, persists)
- [X] T051 [P] [US2] Create TodoItem.razor component in TodoApp/Components/Shared/ with checkbox and description
- [X] T052 [US2] Wire checkbox click to dispatch CompleteTodoCommand via MediatR in TodoItem.razor
- [X] T053 [US2] Add conditional CSS class for strikethrough when IsComplete is true in TodoItem.razor
- [X] T054 [US2] Update TodoList.razor to render TodoItem components for each todo
- [X] T055 [US2] Add EventCallback to TodoItem for OnChanged to notify parent to reload
- [X] T056 [US2] Implement reload logic in TodoList when TodoItem signals change
- [X] T057 [US2] Add CSS styling for strikethrough and checkbox in TodoApp/wwwroot/css/app.css
- [X] T058 [US2] Verify all US2 tests pass (Green phase)
- [X] T059 [US2] Refactor for clean code principles

**Checkpoint**: User Stories 1 AND 2 complete - users can add and complete todos

---

## Phase 5: User Story 3 - Delete Todo (Priority: P3)

**Goal**: Users can remove unwanted todos from the list. Enables cleanup but app is functional without it.

**Independent Test**: Create several todos (US1), click delete on one, verify it disappears and others remain.

### Tests for User Story 3 (TDD - REQUIRED) ✅

- [ ] T060 [P] [US3] Unit test: DeleteTodoCommandHandler_ExistingTodo_RemovesTodo in tests/TodoApp.UnitTests/Handlers/DeleteTodoCommandHandlerTests.cs
- [ ] T061 [P] [US3] Unit test: DeleteTodoCommandHandler_NonExistentTodo_ThrowsNotFoundException in tests/TodoApp.UnitTests/Handlers/DeleteTodoCommandHandlerTests.cs
- [ ] T062 [P] [US3] Unit test: DeleteTodoCommandHandler_LastTodo_LeavesEmptyList in tests/TodoApp.UnitTests/Handlers/DeleteTodoCommandHandlerTests.cs
- [ ] T063 [P] [US3] bUnit test: TodoItem_DisplaysDeleteButton in tests/TodoApp.ComponentTests/Components/TodoItemTests.cs
- [ ] T064 [P] [US3] bUnit test: TodoItem_DeleteButtonClick_CallsDeleteTodoCommand in tests/TodoApp.ComponentTests/Components/TodoItemTests.cs

### Implementation for User Story 3

> **GATE: Tests above MUST be approved and failing before proceeding**

- [ ] T065 [P] [US3] Create DeleteTodoCommand record in TodoApp/Commands/DeleteTodoCommand.cs with Id property
- [ ] T066 [US3] Implement DeleteTodoCommandHandler in TodoApp/Handlers/DeleteTodoCommandHandler.cs (finds todo, removes, persists)
- [ ] T067 [US3] Add delete button to TodoItem.razor component
- [ ] T068 [US3] Wire delete button click to dispatch DeleteTodoCommand via MediatR in TodoItem.razor
- [ ] T069 [US3] Ensure TodoItem notifies parent (TodoList) after deletion to trigger reload
- [ ] T070 [US3] Add CSS styling for delete button in TodoApp/wwwroot/css/app.css
- [ ] T071 [US3] Verify all US3 tests pass (Green phase)
- [ ] T072 [US3] Refactor for clean code principles

**Checkpoint**: User Stories 1, 2, AND 3 complete - full CRUD for todos

---

## Phase 6: User Story 4 - Persist Todos (Priority: P4)

**Goal**: Todos automatically save and survive browser restarts. Makes app practical for real use.

**Independent Test**: Create/modify todos, close browser completely, reopen app, verify all todos and states preserved.

### Tests for User Story 4 (TDD - REQUIRED) ✅

- [ ] T073 [P] [US4] Integration test: TodoPersistence_AfterBrowserRefresh_TodosRemain in tests/TodoApp.E2ETests/TodoPersistenceTests.cs
- [ ] T074 [P] [US4] Integration test: TodoPersistence_EmptyList_RemainsEmpty in tests/TodoApp.E2ETests/TodoPersistenceTests.cs
- [ ] T075 [P] [US4] Integration test: TodoPersistence_MixedCompletionStates_PreservesAll in tests/TodoApp.E2ETests/TodoPersistenceTests.cs
- [ ] T076 [P] [US4] E2E test: StorageUnavailable_ShowsBlockingError in tests/TodoApp.E2ETests/StorageErrorTests.cs

### Implementation for User Story 4

> **GATE: Tests above MUST be approved and failing before proceeding**

> **NOTE**: Most persistence is already handled by AddTodoCommandHandler, CompleteTodoCommandHandler, and DeleteTodoCommandHandler writing to LocalStorage. This phase adds startup checks and error handling.

- [ ] T077 [US4] Add storage availability check in TodoList.OnInitializedAsync
- [ ] T078 [US4] Implement blocking error UI in Index.razor for storage unavailable
- [ ] T079 [US4] Add try-catch in all command handlers with StorageException for quota exceeded
- [ ] T080 [US4] Add non-blocking error notification toast component in TodoApp/Components/Shared/ErrorToast.razor
- [ ] T081 [US4] Wire error notifications to command failures in components
- [ ] T082 [US4] Test storage event synchronization between two browser tabs manually
- [ ] T083 [US4] Verify all US4 tests pass (Green phase)
- [ ] T084 [US4] Refactor error handling for consistency

**Checkpoint**: All user stories complete - production-ready todo app!

---

## Phase 7: End-to-End Testing

**Purpose**: Validate complete user workflows across all stories

- [ ] T085 [P] E2E test: User_CanAddTodoAndSeeInList in tests/TodoApp.E2ETests/TodoWorkflowTests.cs (covers US1)
- [ ] T086 [P] E2E test: User_CanCompleteAndUncompleteTodo in tests/TodoApp.E2ETests/TodoWorkflowTests.cs (covers US1+US2)
- [ ] T087 [P] E2E test: User_CanDeleteTodo in tests/TodoApp.E2ETests/TodoWorkflowTests.cs (covers US1+US3)
- [ ] T088 [P] E2E test: User_CompletesFullWorkflow_AddCompleteDelete in tests/TodoApp.E2ETests/TodoWorkflowTests.cs (covers US1+US2+US3)
- [ ] T089 [P] E2E test: CrossTabSync_ChangesAppearInOtherTab in tests/TodoApp.E2ETests/CrossTabTests.cs (covers US1+US4)
- [ ] T090 E2E test: RapidActions_NoDataLoss in tests/TodoApp.E2ETests/TodoWorkflowTests.cs (tests FR-014)

---

## Phase 8: Polish & Cross-Cutting Concerns

**Purpose**: Improvements affecting multiple user stories

- [ ] T091 [P] Add loading spinner for async operations in TodoApp/Components/Shared/LoadingSpinner.razor
- [ ] T092 [P] Add todo count display in TodoList.razor (e.g., "5 items, 2 complete")
- [ ] T093 [P] Improve mobile responsiveness in TodoApp/wwwroot/css/app.css
- [ ] T094 [P] Add keyboard shortcuts (Enter to add todo, Escape to clear input)
- [ ] T095 Add performance optimization: Virtualization for 100 todos in TodoList.razor
- [ ] T096 [P] Add accessibility attributes (aria-labels, roles) to all components
- [ ] T097 [P] Add animations for todo add/delete transitions in CSS
- [ ] T098 Code cleanup: Remove unused usings, format all files
- [ ] T099 Security review: Verify input sanitization, XSS prevention
- [ ] T100 Run through quickstart.md validation checklist
- [ ] T101 Update README.md with deployment instructions

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - start immediately
- **Foundational (Phase 2)**: Depends on Setup - BLOCKS all user stories
- **User Story 1 (Phase 3)**: Depends on Foundational completion
- **User Story 2 (Phase 4)**: Depends on Foundational completion, integrates with US1
- **User Story 3 (Phase 5)**: Depends on Foundational completion, integrates with US1
- **User Story 4 (Phase 6)**: Depends on Foundational completion, enhances US1-3
- **E2E Testing (Phase 7)**: Depends on all user stories being implemented
- **Polish (Phase 8)**: Depends on all desired user stories

### User Story Dependencies

```
Foundational (Phase 2) - MUST COMPLETE FIRST
    ├─> User Story 1 (P1) - Independent, no dependencies
    ├─> User Story 2 (P2) - Independent, integrates with US1 UI
    ├─> User Story 3 (P3) - Independent, integrates with US1 UI  
    └─> User Story 4 (P4) - Independent, enhances all stories
```

### Within Each User Story

1. **Tests FIRST** (all [P] tests can run in parallel)
2. **Get test approval** (constitutional gate)
3. **Commands/Queries** (can be parallel)
4. **Handlers** (depends on commands/queries)
5. **Components** (can be parallel with handlers if mocking)
6. **Integration** (wire components to handlers)
7. **Verify tests pass** (Green phase)
8. **Refactor** (clean code)

### Parallel Opportunities

**Within Setup (Phase 1)**:
- T004 (NuGet packages) || T005 (test packages)
- T007 (folders) || T008 (Playwright)

**Within Foundational (Phase 2)**:
- T010, T011, T012, T013, T014 can all run in parallel (different files)

**Within User Story 1 Tests**:
- T016, T017, T018, T019, T020, T021, T022, T023, T024, T025, T026 all in parallel (different test files)

**Within User Story 1 Implementation**:
- T027 (AddTodoCommand) || T028 (GetAllTodosQuery)
- T031 (TodoInput) || T032 (TodoList) after handlers done

**Across User Stories** (after Foundational):
- User Story 2 tests + implementation
- User Story 3 tests + implementation  
- User Story 4 tests + implementation
- All can proceed in parallel if team capacity allows

**Within Phase 7 (E2E Tests)**:
- T085, T086, T087, T088, T089, T090 all in parallel

**Within Phase 8 (Polish)**:
- T091, T092, T093, T094, T096, T097 all in parallel

---

## Parallel Example: User Story 1

**Launch all tests together** (after getting approval):
```bash
# All can run simultaneously - different test files
dotnet test --filter AddTodoCommandHandlerTests &
dotnet test --filter GetAllTodosQueryHandlerTests &
dotnet test --filter TodoInputTests &
dotnet test --filter TodoListTests
```

**Launch commands/queries together**:
```bash
# Create both at same time - different files
Task: T027 Create AddTodoCommand.cs
Task: T028 Create GetAllTodosQuery.cs
```

**Launch components together** (after handlers):
```bash
# Create both at same time - different files
Task: T031 Create TodoInput.razor
Task: T032 Create TodoList.razor
```

---

## Implementation Strategy

### MVP First (Recommended)

**Goal**: Get to working product fastest

1. Complete Phase 1: Setup (~30 min)
2. Complete Phase 2: Foundational (~1 hour) ← CRITICAL BLOCKING PHASE
3. Complete Phase 3: User Story 1 (~3 hours)
4. **STOP and VALIDATE**: Test US1 independently
5. Deploy/demo basic todo app (MVP!)
6. Get user feedback before proceeding

**Result**: Working todo app in ~5 hours

### Incremental Delivery (Production Approach)

**Goal**: Deploy value continuously

1. Setup + Foundational → Foundation ready (~1.5 hours)
2. Add User Story 1 → Test independently → **Deploy/Demo (MVP!)**
3. Add User Story 2 → Test independently → **Deploy/Demo (better UX)**
4. Add User Story 3 → Test independently → **Deploy/Demo (cleanup feature)**
5. Add User Story 4 → Test independently → **Deploy/Demo (production ready)**
6. E2E Testing → Polish → **Final production release**

Each increment adds value without breaking previous functionality.

### Parallel Team Strategy

**Goal**: Maximize team throughput

**With 3 developers after Foundational phase completes:**

- **Developer A**: User Story 1 (P1) - 100% focus on core feature
- **Developer B**: User Story 2 (P2) - 100% focus on completion
- **Developer C**: User Story 3 (P3) - 100% focus on deletion

**Integration point**: After all stories done, verify they work together, run E2E tests

**Timeline**: 
- Setup + Foundational: 1.5 hours (team collaborates)
- User Stories in parallel: ~3 hours (each dev works independently)
- Integration + E2E: 1 hour
- Polish: 2 hours
- **Total**: ~7.5 hours vs ~15 hours sequential

---

## Task Summary

### Total Tasks: 101

**By Phase**:
- Setup: 9 tasks
- Foundational: 6 tasks
- User Story 1 (P1): 26 tasks (11 tests + 15 implementation)
- User Story 2 (P2): 18 tasks (7 tests + 11 implementation)
- User Story 3 (P3): 13 tasks (5 tests + 8 implementation)
- User Story 4 (P4): 12 tasks (4 tests + 8 implementation)
- E2E Testing: 6 tasks
- Polish: 11 tasks

**By Type**:
- Tests: 43 tasks (43% following TDD principle)
- Implementation: 47 tasks
- Infrastructure: 11 tasks

**Parallel Opportunities**: 45 tasks marked [P] can run in parallel

### Suggested MVP Scope

**Minimum Viable Product**: Phases 1-3 only (Setup + Foundational + User Story 1)
- **Tasks**: 41 tasks
- **Estimated Time**: 5 hours
- **Deliverable**: Users can add todos and see them persist

**Better MVP**: Add User Story 2 (Complete/Uncomplete)
- **Tasks**: 59 tasks  
- **Estimated Time**: 8 hours
- **Deliverable**: Fully functional basic todo app with core features

---

## Notes

- **[P] marker**: Tasks can run in parallel (different files, no dependencies)
- **[Story] label**: Maps task to user story for traceability (US1, US2, US3, US4)
- **TDD enforced**: All tests must be written and approved before implementation per constitution
- **Independent stories**: Each user story is independently testable and deployable
- **File paths**: All paths assume Blazor WebAssembly single-project structure from plan.md
- **Commit frequently**: After each task or small logical group
- **Stop at checkpoints**: Validate each user story works independently before proceeding
- **Constitutional compliance**: TDD, CQRS, Clean Code, C# 10+ enforced throughout

---

**Ready to implement! Start with Phase 1: Setup**
