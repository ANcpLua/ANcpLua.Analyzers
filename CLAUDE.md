# ANcpLua.Analyzers - Agent Contract

Canonical instruction surface for agents. Edit this file for repo-wide agent rules. Nested
`CLAUDE.md` files are project-local notes and are not the root contract.

## Working Rule

Do not use this file as permission for generic cleanup or best-practice churn.
Cleanup means removing stale, wrong, duplicate, or unowned repo state that is
proven from the checkout. Preserve unrelated dirty files unless Alexander
explicitly asks to handle them.

## Repo Role

`ANcpLua.Analyzers` is the concrete analyzer package in the ANcpLua framework
chain:

```text
ANcpLua.Roslyn.Utilities -> ANcpLua.Analyzers -> ANcpLua.NET.Sdk -> consumers
```

Versions flow this way: this package bundles ANcpLua.Roslyn.Utilities, and the SDK injects this
package. This repository itself builds with a published SDK (`global.json`).

`ANcpLua.Roslyn.Utilities` owns reusable Roslyn helpers. This repo owns concrete
diagnostics, code fixes, docs generation, packaging, and tests. OTel semantic
convention diagnostics moved out of this repo; do not reintroduce them here
unless explicitly requested. The Loom agent/tool-governance rules
`AL1800`-`AL1802` were removed; don't bring them back.

Current active rule IDs live in the `AL1000..AL1799` domain bands. `AL0xxx` is
reserved for sibling analyzer packages and migration mapping only. Rule counts
drift; trust `src/ANcpLua.Analyzers/AnalyzerReleases.*.md`, analyzer classes,
and the docs generator output over prose.

## Commands

```bash
dotnet build ANcpLua.Analyzers.slnx -c Release
dotnet test --project tests/ANcpLua.Analyzers.Tests/ANcpLua.Analyzers.Tests.csproj
dotnet tool run ref warnings ANcpLua.Analyzers.slnx --gate -c Release
dotnet tool run ref warnings tools/ANcpLua.Analyzers.DocsGenerator/ANcpLua.Analyzers.DocsGenerator.csproj --gate -c Debug
dotnet test --project tests/ANcpLua.Analyzers.Tests/ANcpLua.Analyzers.Tests.csproj --filter-method "*AL1000*"
dotnet run --project tools/ANcpLua.Analyzers.DocsGenerator --configuration Release -- --check
dotnet run --project tools/ANcpLua.Analyzers.DocsGenerator --configuration Release -- --enforce-ids
dotnet pack src/ANcpLua.Analyzers/ANcpLua.Analyzers.csproj -c Release -o artifacts -p:PackageId=ANcpLua.Analyzers
```

Use `--filter-method`, not VSTest-style `--filter "FQN~..."`. Tests use xUnit
v3 MTP. The gate before a push is the first four commands: the Release build,
the analyzer test project and the two `ref warnings --gate` runs described
under "Warnings" (run `dotnet tool restore` once for them). The Release build
also runs the analyzer consistency/docs drift guard unless
`-p:SkipAnalyzerConsistencyCheck=true` is passed.

## Warnings

What the compiler, the .NET analyzers and Rider report as a warning comes from
the shared rule set that ANcpLua.NET.Sdk brings since 4.2.1 (`global.json` pins
5.1.19 since 2026-12-11; the set's spec is `docs/specs/shared-rule-set.md` in
`ANcpLua/ANcpLua.NET.Sdk`). `Directory.Build.targets` treats warnings as errors
in every configuration.

- `dotnet tool run ref warnings <solution or project> --gate -c <configuration>`
  builds and runs Rider's inspections, and fails on each warning or error of
  either. The solution runs in Release, the docs generator in Debug.
  `dotnet-tools.json` pins both tools: `ref` (RefTrace) and `jb`, which `ref`
  runs for Rider's part. Without `--gate` it lists each finding with its engine
  and a link to the rule; `--files <file>...` limits the list to the files you
  changed. The `checks` job of `.github/workflows/nuget-publish.yml` runs both
  commands on every pull request and push, and publishing waits for it.
  On this Mac the solution took 27 to 34 s and the docs generator 9 s on
  2026-12-10.
- The second run is for `tools/ANcpLua.Analyzers.DocsGenerator`, which
  `ANcpLua.Analyzers.slnx` does not list. The solution's build compiles it as a
  reference of the test project, so the first run has its build findings; Rider
  inspects only what the solution lists (2026-12-10: two empty `catch` clauses
  there showed up only in a run on the project file). The project is on
  `Microsoft.NET.Sdk` and gets the set from a `PackageReference` to
  `ANcpLua.NET.Sdk`, whose version follows the one in `global.json`.
- The docs generator's run uses `-c Debug`. Given the project file and
  `-c Release`, jb 2026.3.1 read the two referenced projects from their Debug
  outputs: with only Release outputs on disk it reported 7 unresolved names
  such as `AlAnalyzer`, and with Debug outputs present it passed (CI run
  48488538237 and a run on this Mac from empty `bin` and `obj`, 2026-12-10).
  With `-c Debug` the command builds what jb reads. Both configurations run
  the same analyzers, so the findings are the same. Before changing it back,
  run the command from empty `artifacts/bin` and `artifacts/obj` without any
  other build first.
- Fix a finding by a text edit where it is reported, then run again: the set
  holds rules whose fix is such an edit, and the second run shows whether the
  fix brought a new finding.
- `.editorconfig` holds what this repository decides otherwise, with the reason
  in a comment above the key. On 2026-12-11 that is the layout of the code
  (braces on the line of their statement, one alphabetical group of usings) and
  nothing else. A style option written as `value:severity` lowers its rule in a
  build even where a `dotnet_diagnostic` key says `warning` or `error` (probed on
  SDK 11.0.101, 2026-12-10, with IDE0066), so options here carry no suffix.
- The `AL` rules apply to this repository's code at the package's own default
  severities (see "Rule States"): `Directory.Build.props` adds the generated
  `docs/editorconfig/Default.editorconfig` as a global file (`global_level` 50).
  The analyzers that run are the release the SDK injects, and the SDK's own
  severity file for them (`global_level` 13) can be behind `main`. After a
  change of a rule's severity, regenerate the docs before the build, because the
  build reads the profile on disk.
- A `NoWarn` hides a line from the build and from `ref warnings` alike. None is left since
  2026-12-11: the last one, RS1041, stood for a `net11.0` build of `ANcpLua.Analyzers` that nothing
  shipped, and that target is gone. An entry for a line from outside this repository's code is
  fixed at its cause instead, as `InjectTimeProviderPolyfill` does for RS0030 in the polyfill
  package's `TimeProvider.cs`.
- jb 2026.3.1 reports `condition ? dictionary : [with(comparer)]` as compiler
  errors although the compiler accepts it (2026-12-10: AL1603 and AL1606 held
  that form; `Dictionary<,> d = [with(comparer)]` outside a conditional was
  fine). `ref warnings` counts them as errors, so write
  `new Dictionary<,>(comparer)` in that place until a newer jb parses it.

## Layout

```text
CLAUDE.md
.editorconfig                                     # layout and this repo's deviations from the shared rule set
dotnet-tools.json                                 # ref (RefTrace) and jb for the warnings gate
Directory.Build.props                             # common package/build metadata
Directory.Packages.props                          # CPM versions; imports Version.props
Version.props                                     # local overrides ahead of SDK truth only
docs/
  ANcpLua.Analyzers.md                            # generated catalog index
  ANcpLua.Analyzers.sarif                         # generated SARIF manifest
  editorconfig/*.editorconfig                     # generated severity profiles
  rules/AL1XXX_*.md                               # generated per-rule help pages
src/ANcpLua.Analyzers/
  AlAnalyzer.cs                                   # base class, CreateRule, RuleDocs help links
  RuleDocs.cs                                     # help-link URL composition
  Resources.resx                                  # AL1XXXAnalyzerTitle/MessageFormat/Description
  AnalyzerReleases.Shipped.md
  AnalyzerReleases.Unshipped.md
  Analyzers/AL1XXX*.cs                            # one analyzer, grouped analyzer, or helper
  buildTransitive/ANcpLua.Analyzers.props         # CompilerVisibleProperty surface + AlAnalysisMode profile hook
src/ANcpLua.Analyzers.CodeFixes/
  CodeFixes/AL1XXX*.cs
  Refactorings/AR0XXX*.cs
tools/ANcpLua.Analyzers.DocsGenerator/
  *.cs                                            # catalog/docs/editorconfig/SARIF generator
tests/ANcpLua.Analyzers.Tests/
  AL1XXX*Tests.cs
  AnalyzerConventionTests.cs
```

## Analyzer Shape

Single-rule analyzer:

```csharp
namespace ANcpLua.Analyzers.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed partial class Al1xxxDescriptiveNameAnalyzer : AlAnalyzer {
    public const string DiagnosticId = "AL1XXX";

    private static readonly DiagnosticDescriptor s_rule = CreateRule(
        DiagnosticId,
        DiagnosticCategories.Usage,
        DiagnosticSeverity.Warning);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [s_rule];

    protected override void RegisterActions(AnalysisContext context) =>
        context.RegisterSyntaxNodeAction(Analyze, SyntaxKind.InvocationExpression);

    private static void Analyze(SyntaxNodeAnalysisContext context) {
        context.ReportDiagnostic(s_rule, location, arg0);
    }
}
```

Naming contract:

| Element | Rule |
| --- | --- |
| File | `Analyzers/AL1XXXDescriptiveNameAnalyzer.cs` |
| Class | `Al1xxxDescriptiveNameAnalyzer`; use `Al`, not `AL` |
| Modifier | `sealed partial class` |
| Base | Prefer `AlAnalyzer`; direct `DiagnosticAnalyzer` is acceptable for compilation/additional-file analyzers that need custom initialization, properties, or diagnostic tags |
| Namespace | `ANcpLua.Analyzers.Analyzers` |
| Diagnostic ID | Per-analyzer `const string`; no central `DiagnosticIds` class |

Diagnostic ID visibility:

- `private` by default.
- `public` only when a sibling code fix references it via
  `FixableDiagnosticIds => [Al1xxxAnalyzer.DiagnosticId]`.
- Do not make IDs public preemptively.

Descriptor construction:

- Single-rule `AlAnalyzer` analyzers use `CreateRule(id, category, severity)`.
- `CreateRule` derives the help-link URL through `RuleDocs`; do not hardcode
  help links.
- Hand-built descriptors use `RuleDocs.HelpLinkAuto(id)` unless there is a
  proven reason to provide an explicit symbolic name.
- `WellKnownDiagnosticTags.CompilationEnd` and custom diagnostic properties are
  valid reasons to construct `DiagnosticDescriptor`/`Diagnostic.Create`
  manually.

Grouped analyzer skeleton:

```csharp
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed partial class Al1100ToAl1104FormBindingAnalyzer : AlAnalyzer {
    private const string DiagnosticIdAl1100 = "AL1100";
    private const string DiagnosticIdAl1101 = "AL1101";

    private static readonly DiagnosticDescriptor s_ruleAl1100 = CreateRule(
        DiagnosticIdAl1100,
        DiagnosticCategories.AspNetCore,
        DiagnosticSeverity.Error);

    private static readonly DiagnosticDescriptor s_ruleAl1101 = CreateRule(
        DiagnosticIdAl1101,
        DiagnosticCategories.AspNetCore,
        DiagnosticSeverity.Error);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        [s_ruleAl1100, s_ruleAl1101];
}
```

## Resources, Releases, And Docs

Each new diagnostic needs three `Resources.resx` keys:

```text
AL1XXXAnalyzerTitle
AL1XXXAnalyzerMessageFormat
AL1XXXAnalyzerDescription
```

`AnalyzerReleases.Unshipped.md` gets one row per diagnostic under `### New Rules`:

```text
Rule ID | Category | Severity | Notes
--------|----------|----------|-------
AL1XXX | Usage | Warning | Al1xxxDescriptiveNameAnalyzer
```

Severity names in release files: `Error`, `Warning`; `Disabled` is in the
history of 3.2.0 only. A change of severity is a row under `### Changed Rules`.

Each new diagnostic also needs its fix line in `RuleStateCatalog` (docs-generator
tool): `Fix(id, text)`.

Generated surfaces:

- `docs/ANcpLua.Analyzers.md`
- `docs/rules/AL1XXX_*.md`
- `docs/editorconfig/*.editorconfig`
- `docs/ANcpLua.Analyzers.sarif`
- `docs/migration-catalog.md`

Use the docs generator for those files:

```bash
dotnet run --project tools/ANcpLua.Analyzers.DocsGenerator --configuration Release
dotnet run --project tools/ANcpLua.Analyzers.DocsGenerator --configuration Release -- --check
dotnet run --project tools/ANcpLua.Analyzers.DocsGenerator --configuration Release -- --enforce-ids
dotnet run --project tools/ANcpLua.Analyzers.DocsGenerator --configuration Release -- --enforce-ids apply
```

`AnalyzerConventionTests` validates naming, diagnostic IDs, help links, and the
old-to-new ID migration catalog. When removing a rule (see "Rule States" for
when), delete the analyzer, code fix, tests, resources, helpers only it used,
generated editorconfig/SARIF entries, README/catalog mentions, and migration
leftovers that no longer apply; add its row under `### Removed Rules` in
`AnalyzerReleases.Unshipped.md` and an entry in `RemovedRuleCatalog`
(docs-generator tool) with the last commit that has the rule as `RestoreFrom`,
which turns its page into one that explains the removal and names that commit.
The commit message and a `CHANGELOG.md` entry name the same commit. Releases up
to 3.0.0 link help to `docs/rules/` on `main`, so those pages stay; `--check`
fails when a removed rule has no entry (since 2026-12-07). Later releases link to their own tag: the publish workflow
passes `-p:AlHelpLinkRef=<tag>`, read by `RuleDocs.HelpLinkRef`.

`AlIdMigrationCatalog` in the docs-generator tool is the old-to-new ID mapping
source for `docs/migration-catalog.md`. Do not keep a second hand-maintained
renumber plan beside it.

## Categories

Known categories from `ANcpLua.Roslyn.Utilities` include:

```csharp
DiagnosticCategories.Design
DiagnosticCategories.Reliability
DiagnosticCategories.Threading
DiagnosticCategories.Usage
DiagnosticCategories.Style
DiagnosticCategories.AotTesting
DiagnosticCategories.AspNetCore
DiagnosticCategories.OpenTelemetry
DiagnosticCategories.GenAI
DiagnosticCategories.Metrics
DiagnosticCategories.Configuration
DiagnosticCategories.VersionManagement
DiagnosticCategories.RoslynUtilities
```

The OpenTelemetry category may exist in the shared helper surface, but this repo
should not add OTel semantic-convention rules without an explicit request.

## Rule States

Every rule is on: enabled by default at `DiagnosticSeverity.Warning` or
`.Error`, with a fix line in `RuleStateCatalog` (docs-generator tool) that names
the text edit, as in the shared rule set, because an agent cannot act on a
suggestion and no warning is to mean nothing to do. No descriptor is disabled,
`Info` or `Hidden`, and the aliases of `ANcpLua.Roslyn.Utilities`
(`DiagnosticSeverities.Suggestion` is a warning, `HiddenByDefault` is `Info`)
are not used here, so the code says what a consumer gets.

A rule is on when it meets all four criteria of the set's spec
(`docs/specs/shared-rule-set.md` in `ANcpLua/ANcpLua.NET.Sdk`, "The curation by
family"): it reports a defect or moves code toward exhaustive matching,
immutability and static functions; its fix is a text edit; the fix is right
without knowing intent the code does not show; a run on some files reports it
like a run on the solution.

A rule that fails them, that isn't meaningful, cohesive or useful, or that
fails a consumer's gate without catching a real defect is deleted rather than
kept off or tuned (steps under "Resources, Releases, And Docs"). Each rule is
self-contained (analyzer, code fix, tests, resources, page), so it comes back by
copying those files from the commit the removal names. The checks around the
rules (`--check`, the convention tests, the gate) work the same way: one that a
better check covers is replaced, not kept beside it. On 2026-12-11 that removed
AL1700 and the 46 rules 3.2.0 had off, which no ANcpLua repository turned on;
38 rules are on (12 errors).

`--check` and `AnalyzerConventionTests.EveryRule_IsOnWithAFixLine` fail when a
rule has no fix line or its descriptor is disabled, `Info` or `Hidden`. The
lines go into the rule pages, the index and
`docs/editorconfig/Default.editorconfig`.

Changing a rule's severity, ID or category, or removing a rule, is
consumer-visible release-surface work. It has shipped with a raised minor in
`VERSION`: 3.2 for the states of 85 rules, 3.3 for the removal of 47 (neither
breaks a consumer's build: a severity key or `#pragma` for an ID no analyzer
reports is ignored).

## Roslyn Utility Rules

Prefer helpers from `ANcpLua.Roslyn.Utilities`:

```csharp
type.IsEqualTo(other)
type.Implements(interfaceType)
type.InheritsFrom(baseType)
str.StartsWithOrdinal(prefix)
str.EndsWithOrdinal(suffix)
str.EqualsOrdinal(other)
operation.UnwrapAllConversions()
operation.GetOperandName("fallback")
context.ReportDiagnostic(s_rule, location, args)
```

Use these instead of manual `SymbolEqualityComparer`, walking `AllInterfaces`,
walking `BaseType`, or constructing `Diagnostic.Create` directly. Raw
`Diagnostic.Create` is fine when custom properties, fallback locations, or
diagnostic tags are needed.

Use `AsyncContextHelper.IsInsideAsyncContext(node)` for async-context detection.
AL1304 and AL1305 use it. Do not duplicate the walk-up loop.

Use `OperationHelper` for argument-exception checks:

```csharp
OperationHelper.IsArgumentNullException(type)
OperationHelper.IsArgumentException(type)
OperationHelper.IsArgumentOutOfRangeException(type)
OperationHelper.IsAnyArgumentException(type)
```

## Type Resolution

Use `RegisterCompilationStartAction` when resolving compilation types:

```csharp
protected override void RegisterActions(AnalysisContext context) =>
    context.RegisterCompilationStartAction(OnCompilationStart);

private static void OnCompilationStart(CompilationStartAnalysisContext context) {
    if (context.Compilation.GetTypeByMetadataName("System.IAsyncDisposable") is not { } asyncDisposableType) {
        return;
    }

    context.RegisterSyntaxNodeAction(
        ctx => Analyze(ctx, asyncDisposableType),
        SyntaxKind.UsingStatement);
}
```

For two or more type resolutions, prefer `TypeCache<TEnum>` and a local
metadata-name map:

```csharp
private enum KnownType { Task, TaskOfT, ValueTask, ValueTaskOfT }

private static readonly string[] KnownTypeNames = [
    "System.Threading.Tasks.Task",
    "System.Threading.Tasks.Task`1",
    "System.Threading.Tasks.ValueTask",
    "System.Threading.Tasks.ValueTask`1"
];

var cache = new TypeCache<KnownType>(
    type => context.Compilation.GetTypeByMetadataName(KnownTypeNames[(int)type]));
```

Adopted examples include AL1100, AL1104, AL1701, AL1305, and AL1109;
re-grep because this list can drift.

## Test Shape

Analyzer test:

```csharp
using ANcpLua.Analyzers.Analyzers;
using ANcpLua.Roslyn.Utilities.Testing;

namespace ANcpLua.Analyzers.Tests;

public sealed partial class Al1xxxDescriptiveNameTests
    : AnalyzerTest<Al1xxxDescriptiveNameAnalyzer> {
    [Fact]
    public Task ShouldReportWhenConditionMet() =>
        VerifyAsync("""
                    public class C {
                        public void M() {
                            [|Bad()|];
                        }
                    }
                    """);

    [Fact]
    public Task ShouldNotReportWhenConditionNotMet() =>
        VerifyAsync("""
                    public class C {
                        public void M() {
                            Good();
                        }
                    }
                    """);
}
```

Test contract:

| Element | Rule |
| --- | --- |
| File | `tests/ANcpLua.Analyzers.Tests/AL1XXXDescriptiveNameTests.cs` |
| Class | `Al1xxxDescriptiveNameTests` or grouped per-ID test classes for grouped analyzers |
| Modifier | `sealed partial class` |
| Base | `AnalyzerTest<TAnalyzer>`, `CodeFixTest<TAnalyzer, TCodeFixProvider>`, or `CodeFixTestWithEditorConfig<...>` |
| Namespace | `ANcpLua.Analyzers.Tests` |
| Return type | `Task` |
| Diagnostic span | `[|span|]` or `{|AL1XXX:span|}` |
| Negative test | no marker means zero diagnostics |

External stubs should be local constants:

```csharp
private const string AspNetCoreStubs = """
                                       namespace Microsoft.AspNetCore.Mvc {
                                           public abstract class ControllerBase { }
                                           public abstract class Controller : ControllerBase { }
                                       }
                                       """;
```

Use `$$"""` raw interpolation when inserting `{{StubConstant}}`.

## New Analyzer Checklist

1. Allocate an unused `AL1xxx` ID in the correct domain band by checking both
   shipped and unshipped release files, existing analyzers, generated docs, and
   the migration catalog.
2. Search existing analyzers to avoid duplicate coverage or reintroducing
   migrated OTel semantic-convention rules.
3. Add analyzer file under `src/ANcpLua.Analyzers/Analyzers/`.
4. Add resources.
5. Add release row.
6. Add analyzer tests with positive and negative cases.
7. Add code fix provider and code fix tests only when a safe edit exists.
8. Add the `RuleStateCatalog` fix line (see "Rule States"), then regenerate/check
   docs with `tools/ANcpLua.Analyzers.DocsGenerator`.
9. Run Release build and focused/full analyzer tests.

Anti-duplication checks:

- Async checks use `AsyncContextHelper`.
- Type identity uses `.IsEqualTo`.
- Interface checks use `.Implements`.
- Base type checks use `.InheritsFrom`.
- Reporting uses `context.ReportDiagnostic` unless custom properties/tags force
  raw `Diagnostic.Create`.
- No hot-path `compilation.GetSemanticModel(otherTree)`.

## Performance Rules

- Prefer operation analysis when semantic context is needed; syntax analysis is
  fine for pure syntax.
- Use `RegisterCompilationStartAction` for per-compilation type lookup.
- Pre-index cross-tree facts instead of asking for semantic models from unrelated
  trees in hot paths.
- Use `foreach` over Roslyn collections; avoid LINQ allocation on analyzer hot
  paths.
- Do not compare type identity via `ToDisplayString()`.

## Banned Or Sensitive Patterns

| Avoid | Use |
| --- | --- |
| `FluentAssertions` | `AwesomeAssertions` |
| `Microsoft.NET.Test.Sdk` | `xunit.v3.mtp-v2` / SDK-injected MTP packages |
| `--filter "FQN~..."` | `--filter-method` |
| `LangVersion` / `Nullable` in shipping csproj files | SDK-owned defaults |
| central `DiagnosticIds` class | per-analyzer `const string DiagnosticId` |
| manual interface/base walks | Roslyn.Utilities extensions |
| hot-path LINQ | direct loops |

The tools docs-generator project intentionally uses plain `Microsoft.NET.Sdk`
and pins its Roslyn package inline because CPM evaluation from `tools/` does not
pick up the repo version variables. Do not "fix" that into the normal SDK
pattern without revalidating the tool bootstrap. Its inline `ANcpLua.NET.Sdk`
reference brings the shared rule set and nothing else of the SDK; keep its
version equal to the one in `global.json`.

## Toolchain

.NET SDK 11.0.101 (`global.json`). The two shipped assemblies target `netstandard2.0` and nothing
else (since 2026-12-11; the tests and the docs tool, both `net11.0`, load those assemblies). Roslyn `Microsoft.CodeAnalysis` 5.12.0. Compiling against 5.12.0 sets
the consumer floor: a compiler older than 5.12 (every .NET 10 SDK) reports CS9057
and runs none of the rules. The C# 15 APIs `ITypeSymbol.IsUnion`, `IsClosed`,
`GetClosedDerivedTypeInfo` and `UnionCaseTypes` are stable in 5.12.0 and need no
`RSEXPERIMENTAL006` suppression; the memory-safety APIs are still experimental.

## Package Shape

```text
ANcpLua.Analyzers.dll            -> analyzers/dotnet/cs/
ANcpLua.Analyzers.CodeFixes.dll  -> analyzers/dotnet/cs/
ANcpLua.Roslyn.Utilities.dll     -> analyzers/dotnet/cs/
buildTransitive/ANcpLua.Analyzers.props
docs/editorconfig/*.editorconfig -> buildTransitive/editorconfig/
```

Both analyzer assemblies must be in the nupkg for IDE code fix integration.
`ANcpLua.Roslyn.Utilities.dll` is bundled for analyzer runtime dependencies.
`buildTransitive/ANcpLua.Analyzers.props` exposes `<AlAnalysisMode>` and imports
the generated editorconfig profiles for consumers.

Local development uses the project default `PackageId=Dummy` to avoid the SDK's
self-reference cycle. CI/release pack uses `-p:PackageId=ANcpLua.Analyzers`.

## Version Chain

Version truth usually lives in the published `ANcpLua.NET.Sdk` package's
`Build/Common/Version.props`, then flows into consumer projects through the SDK.
This repo's `Version.props` is a local override imported by
`Directory.Packages.props` after the SDK copy.

Rules before touching versions:

- Do not point SDK truth at a package version that is not on NuGet; restore
  fails with `NU1102`.
- A repo-local variable for this repo's own package should point to the last
  published version, not the version being built.
- `VersionPrefix`/`VersionSuffix` in `Directory.Build.props` describe local pack
  output; they are not the self-reference package version.
- CI computes the package version: `VERSION` (MAJOR.MINOR) plus the number of
  commits since `VERSION` last changed. Raising `VERSION` ships a new minor or
  major with the same push (since 2026-12-10).
- Central Package Management turns transitive downgrade conflicts into hard
  restore errors; read `NU1109` details before retrying.
- A local override equal to or below SDK truth is stale; prune it when the SDK
  publishes matching values.
- A push to `main` publishes when the diff since the last release touches
  anything outside `docs/**/*.md`, `docs/ANcpLua.Analyzers.sarif`, `tests/`, `tools/`,
  `.github/`, `CHANGELOG.md`,
  `dotnet-tools.json`, `verify-published-versions.ps1`, `renovate.json`, `nuget.config` and the
  agent instruction files. A change of the `"ANcpLua.NET.Sdk"` line in `global.json`
  alone does not count: the SDK builds this repository, and if its bump published,
  SDK → Analyzers → SDK would release in a loop (2026-12-10). The bump ships with the
  next change that reaches the package. The build, the tests on Linux, Windows and macOS and
  the `checks` job gate it; the run then tags the commit it built `vX.Y.Z`. A
  push needs no tag of its own.
- Verify package versions through the NuGet flat-container API before bumping.

Releasing: a push to `main` that changes the package publishes it, and the run's
notice names the version. Renovate carries it on: `ANcpLuaAnalyzersVersion` in
`ANcpLua.NET.Sdk/src/Build/Common/Version.props` has a renovate comment, so once
the flat-container index lists the version, Renovate opens the bump there and
merges it when the SDK's CI passes; the SDK then publishes, and consumers get the
new analyzers through their own Renovate bump of the SDK (since 2026-12-10). The
`ANcpLuaRoslynUtilities*` pins in this repo's `Version.props` follow
ANcpLua.Roslyn.Utilities the same way.
`CHANGELOG.md` records the removal of rules with the commit to restore them from
(since 3.3.0) and stops at 3.0.1 for everything else; the GitHub release of each
version lists its commits. To see what a push shipped, read the run's notice ("Published X.Y.Z from …" or "Nothing to
publish"; `gh run list --commit <sha> --workflow nuget-publish.yml`), or `git tag --contains <sha>`
for the first release that carries the commit. nuget.org's flat-container index lists a new version
some minutes after the push (ANcpLua.NET.Sdk 5.1.1 was not listed ten minutes after, 2026-12-10). A
cancelled run on `main` is one that a newer push replaced, not a failure.

Useful variable names:

| Package | Variable |
| --- | --- |
| Microsoft.CodeAnalysis.CSharp / Workspaces | `$(RoslynVersion)` |
| ANcpLua.Analyzers | `$(ANcpLuaAnalyzersVersion)` |
| ANcpLua.Roslyn.Utilities | `$(ANcpLuaRoslynUtilitiesVersion)` |
| ANcpLua.Roslyn.Utilities.Sources | `$(ANcpLuaRoslynUtilitiesSourcesVersion)` |
| ANcpLua.Roslyn.Utilities.Polyfills | `$(ANcpLuaRoslynUtilitiesPolyfillsVersion)` |
| ANcpLua.Roslyn.Utilities.Testing | `$(ANcpLuaRoslynUtilitiesTestingVersion)` |
| xunit.v3.mtp-v2 | `$(XunitV3Version)` |
| AwesomeAssertions | `$(AwesomeAssertionsVersion)` |

As of the current local `Version.props`, the Roslyn.Utilities chain is on the
`5.0.x` line (built for .NET 11 and Roslyn 5.12).

## Cross-Repo Bootstrap

The framework repos are coupled:

```text
ANcpLua.Roslyn.Utilities
ANcpLua.NET.Sdk
ANcpLua.Analyzers
```

Changing package variables has transitive effects because the SDK injects
analyzer packages through `GlobalPackageReference`. Renovate moves the pins up
the chain once nuget.org lists a version (renovate comments in `Version.props`;
see "Releasing").

Branch protection, release flow, dependency graph, and shared framework
conventions live in `ANcpLua/renovate-config`. This file only records repo-local
rules.
