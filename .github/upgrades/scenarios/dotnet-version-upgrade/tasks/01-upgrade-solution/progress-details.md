# Task Progress Details

## Files modified

- `PracticeExercise5/PracticeExercise5.csproj`
- `UnitTests/UnitTests.csproj`
- `README.md`
- `CLAUDE.md`

## Issues resolved

- Retargeted both projects from `net9.0` to `net10.0`.
- Updated `MSTest.TestAdapter` and `MSTest.TestFramework` from 4.5.2 to the .NET 10-supported 4.5.3.
- Updated the documented SDK requirement and repository guidance.
- Confirmed no vulnerable packages with `dotnet list UnitTests/UnitTests.csproj package --vulnerable --include-transitive`.

## Build and test results

- `dotnet build PracticeExercise5.sln`: succeeded, 0 errors, 9 pre-existing nullable warnings in `PracticeExercise5/BinarySearchTree.cs`.
- Pre-upgrade `BasicTests`: 22 failed, 18 passed.
- Post-upgrade `BasicTests`: 22 failed, 18 passed.
- Post-upgrade `AdvancedTests`: 29 failed, 14 passed.
- Post-upgrade run of both test classes: 51 failed, 32 passed, 83 total. Failures are existing unfinished BST behavior; no project behavior code was changed.
- The unfiltered pre-upgrade `dotnet test` did not complete within 300 seconds; the filtered run covering both test classes completed.
