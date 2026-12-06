# Upgrade the solution to .NET 10

## Objective

Retarget both projects in `PracticeExercise5.sln` to `net10.0`, resolve the assessment's test-package recommendations inline, and validate the resulting solution without changing unrelated BST behavior.

## Scope

- `PracticeExercise5/PracticeExercise5.csproj`
- `UnitTests/UnitTests.csproj`
- `README.md`
- `CLAUDE.md`

## Research

- Both projects are SDK-style and currently target `net9.0`.
- The application has no package or API compatibility findings.
- The test project references the application and has no API compatibility findings. The assessment flags `MSTest.TestAdapter` and `MSTest.TestFramework` 4.5.2 as deprecated and recommends 4.5.3 for both; .NET 10 package compatibility checks also return 4.5.3.
- Test coverage generation was not recommended. There is no `global.json`; the installed SDK is 10.0.404.
- The worktree already contains user edits in `PracticeExercise5/BinarySearchTree.cs` and `UnitTests/BasicTests.cs`. Those files are outside this task's change scope.

## Baseline

- `dotnet test PracticeExercise5.sln --no-restore --filter "FullyQualifiedName~BasicTests"` completed before the upgrade with 22 failed and 18 passed tests. Failures are existing BST stubs and behavior (including `PreOrderKeys`, removal, and height), not framework compatibility failures.
- The unfiltered baseline `dotnet test PracticeExercise5.sln` reported BST failures but did not complete within 300 seconds; it was stopped. Do not treat that run as a full-suite result.
- The baseline build emitted nullable warnings in the pre-existing `BinarySearchTree.cs` worktree edits.

## Validation

- `dotnet build PracticeExercise5.sln` succeeded for both `net10.0` projects with 0 errors. It emitted the same 9 nullable warnings from the pre-existing `BinarySearchTree.cs` changes.
- The post-upgrade `BasicTests` run again reported 22 failed and 18 passed tests, matching its pre-upgrade baseline.
- The post-upgrade `AdvancedTests` run reported 29 failed and 14 passed tests. All 83 tests across the two test classes were run together; the result was 51 failed and 32 passed. Failures are in the pre-existing BST implementation and are outside this framework-only task.
- The unfiltered pre-upgrade `dotnet test` did not finish within 300 seconds; the full filtered run covering both test classes completed in 82 ms.

## Behavioral API review

The assessment found no API compatibility changes or behavioral API notices in either project. This upgrade changes project target/package metadata only; no application behavior changes are intended.
