# .NET Version Upgrade

## Confirmed Parameters

- Target framework: `net10.0` (.NET 10 LTS; support ends November 2028)
- Scope: the full `PracticeExercise5.sln` solution
- Flow mode: automatic

## Source Control

- Working branch: `main`
- Commit strategy: do not create commits

## Existing Worktree Changes

These edits were present before the upgrade and must be preserved without modification:

- `PracticeExercise5/BinarySearchTree.cs`
- `UnitTests/BasicTests.cs`

Keep the upgrade limited to changes required to target .NET 10 and preserve solution behavior.

## Upgrade Options

### Strategy
- Upgrade Strategy: All-At-Once

### Compatibility
- Unsupported Packages: Resolve Inline (2 packages flagged by the assessment)

## Strategy

**Selected**: All-At-Once
**Rationale**: The solution has two modern .NET 9 projects, a clear one-level dependency, and no API migration issues.

### Execution Constraints
- Upgrade all projects together in one operation.
- Verify that the .NET 10 SDK is available and any `global.json` pin is compatible before changing project files.
- Restore dependencies, then run one bounded solution build-and-fix pass.
- Run the existing test suite and distinguish any pre-existing failures from regressions caused by the upgrade.
- Preserve the pre-existing edits in the two listed files and do not create commits.
