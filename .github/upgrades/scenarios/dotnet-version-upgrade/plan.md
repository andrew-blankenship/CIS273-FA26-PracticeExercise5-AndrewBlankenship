# .NET 10 Upgrade Plan

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-At-Once | The solution has two modern .NET 9 projects, a clear one-level dependency, and no API migration issues. |
| Unsupported Packages | Resolve Inline | The assessment flags two deprecated MSTest packages and recommends version 4.5.3 for both, so they can be handled inline with the framework update. |

### Selected Strategy
**All-At-Once** — All projects upgraded simultaneously in a single operation.
**Rationale**: 2 projects, both on .NET 9, with a clear one-level dependency and no API compatibility issues.

## Projects

- `PracticeExercise5/PracticeExercise5.csproj` — console application
- `UnitTests/UnitTests.csproj` — MSTest project referencing the application

### 01-upgrade-solution: Upgrade the solution to .NET 10

Upgrade both SDK-style projects in `PracticeExercise5.sln` from `net9.0` to `net10.0` together. Verify the .NET 10 SDK and any repository SDK pin before editing, then restore and validate the solution. The assessment reports no API compatibility changes and identifies two deprecated test dependencies (`MSTest.TestAdapter` and `MSTest.TestFramework`), recommending version 4.5.3 for both. Apply those compatible versions inline in the test project, preserve existing test behavior, and avoid unrelated package churn.

The working tree already contains user edits in `PracticeExercise5/BinarySearchTree.cs` and `UnitTests/BasicTests.cs`. Keep those changes intact, and use the pre-upgrade test results to distinguish existing failures from any regressions introduced by retargeting.

**Done when**: Both projects target `net10.0`; dependencies restore without unresolved compatibility issues; the solution builds successfully; the existing test suite is run and any failures are shown to be pre-existing or fixed when caused by the upgrade; and the pre-existing user edits remain unchanged.
