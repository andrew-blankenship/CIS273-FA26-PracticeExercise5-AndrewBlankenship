# Upgrade Progress

## Behavioral API review

The assessment reported no binary-incompatible, source-incompatible, or behavioral API changes for either project. No application source changes were needed for the .NET 10 upgrade.

## Validation

- `dotnet build PracticeExercise5.sln` succeeded on .NET 10 with 0 errors. The 9 nullable warnings come from pre-existing changes in `PracticeExercise5/BinarySearchTree.cs`.
- The pre-upgrade `BasicTests` baseline and post-upgrade run both reported 22 failures and 18 passes. The failures concern existing unfinished BST behavior.
- The post-upgrade full filtered run of both test classes completed: 51 failed, 32 passed, 83 total. The failures are existing BST stubs/behavior, not framework migration issues.
- The unfiltered pre-upgrade `dotnet test PracticeExercise5.sln` did not complete within 300 seconds and was stopped; the filtered run covered both test classes and completed.
