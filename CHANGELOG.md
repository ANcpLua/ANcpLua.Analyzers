# Changelog

Not kept after 3.0.1 (2026-12-10) except for removed rules: every push to `main` that changes the
package publishes it, and its GitHub release lists the commits. A removal names the last commit that
has the rule, because the rule comes back by copying its files from there, and the page of a removed
rule links here. The entries under `[Unreleased]` shipped with 3.1.0.

## [3.3.0] - 2026-12-11

### Removed

47 rules, 30 code fixes and the refactoring AR0002. Each comes back by copying its analyzer, code fix,
tests and resources from commit `b457a07`, the last commit that has them; its page under `docs/rules/`
explains the removal.

- **AL1700** (anonymous function can be made static). On by default, it failed a consumer's gate
  without catching a defect: 46 findings in Paperless on 2026-12-11, once ANcpLua.NET.Sdk 6.0 no
  longer lowered it to a suggestion. **AR0002** (make lambdas static in a file, project or solution)
  went with it: it ran AL1700's analysis and had none of its own.
- **The 46 rules that 3.2.0 had off by default**, which no ANcpLua repository turned on: AL1005,
  AL1009–AL1012, AL1105–AL1108, AL1200–AL1220, AL1307–AL1309, AL1311–AL1314, AL1405, AL1407–AL1409,
  AL1501–AL1503, AL1702 and AL1703. The helpers only they used (`GuardPatterns`, `GuardCodeFixes`,
  `MappingRegistry`) and the compiler-visible `TargetFrameworks` property that AL1011 read went too.
  The `AL1200..1299` band has no rule left.

### Changed

- Every rule is on by default, a warning or an error. `--check` and
  `AnalyzerConventionTests.EveryRule_IsOnWithAFixLine` fail on a descriptor that is disabled, `Info`
  or `Hidden`; a rule that is not worth a warning is deleted instead. The rule pages, the index and
  `Default.editorconfig` carry only fix lines.
- `AnalyzerReleases.Shipped.md` records the 46 changed rules of 3.2.0, which were still in
  `AnalyzerReleases.Unshipped.md`.

## [Unreleased]

### Repository

- Builds with ANcpLua.NET.Sdk 5.0.0, which brings the shared rule set: one decision per rule for the
  compiler, the .NET analyzers and Rider's inspections. `.editorconfig` keeps the layout of the code and
  the severities of the `AL` rules on this repository's own code; its other keys and every `NoWarn` but
  one (RS1041 for the `net11.0` build) are gone. The gate runs `ref warnings --gate` on the solution and
  on the docs generator, locally and in the new `warnings.yml`, which `nuget-publish.yml` calls before it
  publishes. `ref` (RefTrace 0.17.1) and `jb` (2026.3.1) are pinned in `dotnet-tools.json`.
- The findings of that rule set are fixed. What the rules report is unchanged: AL1204, AL1603 to AL1605
  and AL1606 got equivalent rewrites, the unread reason texts of AL1606's version table are comments now,
  and the two assemblies no longer compile the unused internal `TimeProvider` polyfill.

## [3.0.1] - 2026-12-07

### Removed

- **AL1800–AL1802** (Loom agent/tool governance) and their `AL18xx` band. Loom is no longer used;
  the rules targeted `[LoomTool]` attributes that nothing ships anymore.
- **AL1504** (`[DuckDbTable]` type must be partial, with its code fix) and **AL1505** (conflicting
  `[DuckDbColumn]` ordinals). Both checked only qyl's `Qyl.Collector.Storage` attributes; qyl is no
  longer maintained.

### Changed

- Bundles ANcpLua.Roslyn.Utilities 5.0.1 (built for .NET 11 and Roslyn 5.12) instead of 3.0.0.
- Help links point at the release tag (`/blob/vX.Y.Z/docs/rules/…`) instead of `main`, so a released
  package keeps working links after a rule is renamed or removed on `main`. The publish workflow passes
  the tag as `-p:AlHelpLinkRef`; every other build links to `main`.
- The package description names 85 rules in `AL1000`–`AL1799` and 36 code fixes.

### Fixed

- Rule pages said "Code fix: No" for every rule, because the docs generator looked for code fixes only in
  the analyzer assembly. It now reads `ANcpLua.Analyzers.CodeFixes.dll`: 36 rules have a code fix, and the
  docs check fails if it finds none.
- The help links of 3.0.0 and earlier for AL1504, AL1505 and AL1800–AL1802 returned 404 after those rules
  left `main`. Each now has a generated page at that path that explains the removal and links to the page
  as released in v3.0.0; the docs check fails when a rule under "Removed Rules" in the release tracking
  files has no such page.

### Repository

- Builds with ANcpLua.NET.Sdk 4.0.1, which ships Roslyn 5.12.0 and Basic.Reference.Assemblies 1.8.15;
  the local `[AHEAD]` overrides for them are gone.

## [3.0.0] - 2026-11-23

### Breaking

- **Requires a Roslyn 5.12 compiler (.NET SDK 11.0.100 or later).** The analyzers and code fixes now compile
  against `Microsoft.CodeAnalysis` 5.12.0 instead of 5.9.0. A .NET 10 SDK, or an IDE whose compiler is older
  than 5.12, reports CS9057 and runs none of the rules. Move the consuming repository to SDK 11 first.

### Changed

- The repository builds with .NET SDK 11.0.100 and targets `net11.0` (plus `netstandard2.0` for the shipped
  assemblies), with C# 15 collection expression arguments (`[with(StringComparer.Ordinal), ...]`) in place of
  collection initializers.
- **AL1600** maps `Basic.Reference.Assemblies.Net110` to `BasicReferenceAssembliesVersion`.

- **Messages now carry the fix.** Agents read diagnostics from build output and never run a code fix, so the
  messages of 32 rules were rewritten to say what to write instead (AL1000-AL1008, AL1011, AL1012, AL1109,
  AL1208, AL1301-AL1303, AL1313, AL1400, AL1402-AL1406, AL1500-AL1502, AL1504, AL1505, AL1601, AL1606, AL1700,
  AL1703). IDs, severities, categories and titles are unchanged.
- **Help pages name the fix** for AL1000, AL1001, AL1005-AL1008 and AL1402-AL1404: their descriptions (and with
  them `docs/rules/*.md` and the SARIF manifest) end with what to write instead.
- **AL1011** names the exact replacement statement, for example `ArgumentNullException.ThrowIfNull(value);`,
  instead of only the style keyword.

### Fixed

- **AL1208** printed the operand where the replacement belongs (`Use 'value' instead of null-coalescing throw`).
  It now prints `Use 'Guard.NotNull(value)' instead of 'value ?? throw new ArgumentNullException(nameof(value))'`.
- **AL1500** no longer lists the leaves below an intermediate type as missing when the switch has an arm for
  that intermediate type (`GateMoving => ...` covers `GateOpening` and `GateClosing`), which matches how the
  compiler counts arms over C# 15 `closed` hierarchies. A discard or an arm for the root type still does not count.

### Added (repository only)

- Tests that run every analyzer over C# 15 `union` declarations and `closed` hierarchies and fail on an
  analyzer crash (AD0001) or on any report against code the compiler accepts.

## [2.1.8] - 2026-10-19

### Fixed

- **AL1210** reports only when `ANcpLua.Roslyn.Utilities.StringComparisonExtensions` has an overload for the
  call's argument types. `s.Contains('_', StringComparison.Ordinal)` is no longer flagged (there is no
  `ContainsOrdinal(char)`), while `s.IndexOf('x', StringComparison.Ordinal)` still maps to `IndexOfOrdinal(char)`.

### Changed (repository only)

- The publish workflow runs the analyzer tests before packing.
- The AR0001 `#pragma warning disable AL1210` (and its incorrect comment) is gone.
- The `[tests/**/*.cs]` editorconfig block that "relaxed" rules to warning is gone: under
  `TreatWarningsAsErrors` it relaxed nothing and tightened the Info rules. AL1408 stays off in tests, with
  its reason. The test project's `NoWarn` for AL1210 is gone; the build stays at zero warnings.

## [2.1.7] - 2026-10-19

### Fixed

- **Consumers now pass the MSBuild properties the analyzers read.** The `CompilerVisibleProperty` items sat in
  `build/ANcpLua.Analyzers.props`, which NuGet never imports because the package also has `buildTransitive/`.
  They now live in `buildTransitive/ANcpLua.Analyzers.props`, and the `build/` copy is gone. Effects in consumer
  builds:
  - **AL1406/AL1407** see `PublishAot`/`IsAotCompatible` and report in AOT-targeting projects (previously they
    never fired unless another package exposed those properties).
  - **AL1601** recognizes Central Package Management through `ManagePackageVersionsCentrally`.
  - **AL1011** sees `TargetFrameworks` (newly exposed) and treats multi-target projects as multi-target.
  - `EventSourceSupport` is no longer exposed; no rule reads it.
- A convention test fails when an analyzer reads a `build_property.*` key that the `buildTransitive` props
  doesn't expose.

### Changed (repository only)

- `.editorconfig`: AL1600/AL1601/AL1602 lines under `[*.cs]` sections are gone. Those rules report on
  `Directory.Packages.props`/`Version.props`, which only global configs reach.
- `Directory.Packages.props`: eight `PackageVersion Update` items that matched nothing or re-set the same
  value are gone (evaluated package items are identical).
- `global.json`: unused `ANcpLua.NET.Sdk.Web`/`.Test` pins removed.

## [2.1.6] - 2026-10-19

### Changed

- Bundles **ANcpLua.Roslyn.Utilities 3.0.0** (was 2.2.48). No diagnostic, severity or code-fix change.
- Repository: `Version.props` carries Renovate annotations for the Roslyn.Utilities and analyzer-testing
  versions, and the two `ANcpLua.Roslyn.Utilities*` entries are gone from `global.json` `msbuild-sdks`
  (they are plain library packages, not MSBuild SDKs; Renovate bumped only them in #212 and left the
  versions the build actually restores on 2.2.48). The stale `AwesomeAssertionsVersion` override equal to
  ANcpLua.NET.Sdk 3.4.49 is removed.

## [2.1.5] - 2026-10-14

### Fixed

- **AL1602** reads every `Version.props` passed as an additional file, so a variable the MSBuild SDK's own
  Version.props defines (ANcpLua.NET.Sdk 3.4.49 passes it) is no longer reported as undefined. The hardcoded
  list of "SDK-provided" variable names is gone: it fell behind each time the SDK added a variable
  (`SystemSecurityCryptographyPkcsVersion`, `DotNetRuntimeVersion` in 3.4.48).

## [2.1.4] - 2026-10-14

### Fixed

- **AL1012** no longer fires on `using` or `await using` declarations. Its code fix merged `using var x = M(); if (x is null) return;` into `if (M() is not { } x) return;`, which drops the dispose (found in qyl's `WorkloadEmitter`, where the activity would never end).

## [2.0.0] - 2026-05-25

### Changed (BREAKING)

- **Diagnostic ID renumber.** All 89 active diagnostic IDs renumbered into nine 100-wide domain bands (`AL1000..AL1899`) to avoid collisions with sibling analyzer packages (`ANcpLua.AotReflection` AL0097–AL0100, `ANcpLua.ExtensibleEnumMirror` AL0200–AL0202, `ANcpLua.DiscriminatedUnion` AL0300–AL0303). Old `AL0xxx` IDs no longer fire from this assembly. Full old→new mapping in `docs/migration-catalog.md`. Consumers must rewrite any `.editorconfig` / `.globalconfig` / `#pragma warning disable` / `<NoWarn>` references to the new IDs.
- Resource keys in `Resources.resx` and `CodeFixResources.resx` renamed in lockstep (`AL{old}AnalyzerTitle` → `AL{new}AnalyzerTitle`, etc.).
- Help-link URLs follow the new IDs (`https://ancplua.mintlify.app/analyzers/rules/AL1000` etc.).
- Class names follow the new IDs (`Al1000…Analyzer`, `Al1000…CodeFixProvider`, `Al1000…Tests`).

### Removed

- 44 orphan resource-key prefix groups (≈132 keys) in `Resources.resx` and 13 orphan keys in `CodeFixResources.resx` — leftover from the OTel-analyzer fork that has long since migrated to `Qyl.OpenTelemetry.SemanticConventions.Analyzers` (AL0010, AL0012, AL0013, AL0061–AL0079, AL0083, AL0085–AL0093, AL0096, AL0107–AL0110, AL0113, AL0124, AL0131–AL0136). These keys had no consumer-visible behavior; they were emitting raw key names instead of localized strings.
- Stale `.editorconfig` severity blocks for `AL0010/AL0012/AL0013/AL0038/AL0074` (non-existent diagnostics in this repo).
- Dead `AL0096` mentions in `AotContext.cs` and `build/ANcpLua.Analyzers.props` AOT-rule comment.

### Migration

Use the mapping table in `docs/migration-catalog.md` to script-rewrite any `AL\d{4}` reference in consumer projects. Common rewires: `AL0001` → `AL1000`, `AL0026` → `AL1701`, `AL0030` → `AL1202`, `AL0126` → `AL1313`.

## [1.20.2] - 2026-03-20

### Fixed

- AL0032: Only fire when `OrEmpty()` extension method is available in the compilation
- AL0033: Only fire when `ToImmutableArrayOrEmpty()` extension method is available in the compilation

## [Unreleased]

### Added

- GitHub Actions workflow to remind about .NET 11 GA adoption on 2026-12-01
- Dependabot ignore rule for .NET 11 SDK previews/RCs

### Fixed

- NuGet package description out of sync with actual diagnostic/code fix counts
- Stale `nupkg/` directory (pre-UseArtifactsOutput artifact)

### Removed

- Telemetry-adjacent diagnostics and code fixes now homed in `ANcpLua.OpenTelemetry.SemanticConventions.Analyzers`: AL0013, AL0061, AL0063, AL0064, AL0065, AL0066, AL0067, AL0068, AL0069, AL0070, AL0071, AL0072, AL0073, AL0074, AL0075, AL0076, AL0077, AL0078, AL0079, AL0083, AL0085, AL0086, AL0088, AL0089, AL0090, AL0091, AL0092, AL0093, AL0096, AL0107, AL0108, AL0109, AL0110, AL0113, AL0124, AL0131, AL0135
- `verify-published-versions.ps1` — superseded by AL0017/AL0018/AL0019 compile-time enforcement
