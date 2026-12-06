# UnitTests/UnitTests.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** DotNetCoreApp
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 5
- **Number of Files with Incidents**: 1
- **Lines of Code**: 1233
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

## Related Projects

**Depends on (1)** — projects this one references:

- [/Users/drewblankenship/Documents/GitHub/CIS273-FA26-PracticeExercise5-AndrewBlankenship/PracticeExercise5/PracticeExercise5.csproj](../projects/PracticeExercise5.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["UnitTests.csproj"]
        MAIN["<b>📦&nbsp;UnitTests.csproj</b><br/><small>net9.0</small>"]
        click MAIN "../projects/UnitTests.md"
    end
    subgraph downstream["Dependencies (1)"]
        P1["<b>📦&nbsp;PracticeExercise5.csproj</b><br/><small>net9.0</small>"]
        click P1 "../projects/PracticeExercise5.md"
    end
    MAIN --> P1

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 1884 |  |
| ***Total APIs Analyzed*** | ***1884*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| MSTest.TestAdapter | 4.5.2 | — | 🔵 Optional | NuGet package is deprecated |
| MSTest.TestFramework | 4.5.2 | — | 🔵 Optional | NuGet package is deprecated |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

