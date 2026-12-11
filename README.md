[![NuGet ANcpLua.Analyzers](https://img.shields.io/nuget/v/ANcpLua.Analyzers?label=ANcpLua.Analyzers&color=0891B2)](https://www.nuget.org/packages/ANcpLua.Analyzers/)
[![NuGet ANcpLua.NET.Sdk](https://img.shields.io/nuget/v/ANcpLua.NET.Sdk?label=.NET.Sdk&color=0891B2)](https://www.nuget.org/packages/ANcpLua.NET.Sdk/)
[![NuGet ANcpLua.Roslyn.Utilities](https://img.shields.io/nuget/v/ANcpLua.Roslyn.Utilities?label=.Roslyn.Utilities&color=0891B2)](https://www.nuget.org/packages/ANcpLua.Roslyn.Utilities/)
[![.NET](https://img.shields.io/badge/.NET-netstandard2.0-512BD4)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

# ANcpLua.Analyzers

Roslyn diagnostic analyzers and code fixes for modern C# correctness, async and threading reliability, AOT and trim safety, ASP.NET Core / Aspire hosting, Roslyn-author hygiene, package/version management, and the ANcpLua Roslyn-utilities helper API — 85 rules across 8 domain bands.

3.0.1 ships these 85 rules. 3.0.0 had 90: these 85 plus AL1504, AL1505 and AL1800–AL1802, which 3.0.1 removed (see [Removed rules](docs/ANcpLua.Analyzers.md#removed-rules) and the [changelog](CHANGELOG.md)).

Targets: `netstandard2.0` (Roslyn host requirement)

Host floor: built against `Microsoft.CodeAnalysis` 5.12.0, so a Roslyn 5.12+ compiler host is required — .NET SDK 11.0.100 bundles Roslyn 5.12. An older host, such as any .NET 10 SDK, reports [CS9057](https://github.com/dotnet/roslyn/issues/64754) and skips every rule in this package rather than running a subset.

## Family

| Package | Contents |
|---|---|
| [`ANcpLua.Analyzers`](https://www.nuget.org/packages/ANcpLua.Analyzers/) | Roslyn diagnostic analyzers + code fixes (this package) |
| [`ANcpLua.NET.Sdk`](https://www.nuget.org/packages/ANcpLua.NET.Sdk/) | MSBuild SDK that auto-injects this analyzer package and shared `.editorconfig` defaults |
| [`ANcpLua.Roslyn.Utilities`](https://www.nuget.org/packages/ANcpLua.Roslyn.Utilities/) | Shared Roslyn helpers, extensions, and `Guard.*` API the `AL12xx` band promotes |

## Domain bands

| Range | Domain | Rules |
|---|---|---|
| `AL1000..1099` | Correctness / language pitfalls | 13 |
| `AL1100..1199` | ASP.NET Core / Aspire / web hosting | 10 |
| `AL1200..1299` | Roslyn Utilities helper API surface | 21 |
| `AL1300..1399` | Async / threading / reliability | 15 |
| `AL1400..1499` | AOT / trim safety | 10 |
| `AL1500..1599` | Roslyn-author hygiene | 5 |
| `AL1600..1699` | Package / version management / doc alignment | 7 |
| `AL1700..1799` | Style | 4 |

`AL0xxx` is reserved for sibling packages in the ANcpLua family that ship their own AL-prefixed analyzers. `AL1800..AL9999` is reserved for future bands (AL1800–AL1802 shipped up to 3.0.0).

## Rules

Each rule has one of two states, as in the [shared rule set](https://github.com/ANcpLua/ANcpLua.NET.Sdk/blob/main/docs/specs/shared-rule-set.md) of ANcpLua.NET.Sdk. On is `Warning` or `Error`: the finding is a defect or moves code toward exhaustive matching, immutability and static functions, and its fix is a text edit. `Off` is disabled by default: the reported code has no defect, the fix depends on intent the code does not show, or it is no text edit. No rule is a suggestion. 39 rules are on and 46 are off since 3.2.0; the [rule index](docs/ANcpLua.Analyzers.md) has the fix line or the reason for each, and a repository that wants an `Off` rule sets `dotnet_diagnostic.<id>.severity = warning` in its `.editorconfig`.

### Correctness / language pitfalls (`AL1000..1012`)

| ID | State | Title |
|---|---|---|
| AL1000 | Error | Prohibit reassignment of primary constructor parameters |
| AL1001 | Warning | Don't repeat negated patterns |
| AL1002 | Error | Don't divide by constant zero |
| AL1003 | Warning | Use pattern matching when comparing Span with constants |
| AL1004 | Warning | Use SequenceEqual when comparing Span with non-constants |
| AL1005 | Off | Field name conflicts with primary constructor parameter |
| AL1006 | Error | GetSchema should be explicitly implemented |
| AL1007 | Error | GetSchema must return null and not be abstract |
| AL1008 | Error | Don't call IXmlSerializable.GetSchema |
| AL1009 | Off | Avoid lock keyword on non-Lock types |
| AL1010 | Off | Prefer pattern matching for null and zero comparisons |
| AL1011 | Off | Normalize null-guard style |
| AL1012 | Off | Combine declaration with subsequent null-check |

### ASP.NET Core / Aspire (`AL1100..1109`)

| ID | State | Title |
|---|---|---|
| AL1100 | Error | IFormCollection requires explicit attribute |
| AL1101 | Error | Multiple structured form sources |
| AL1102 | Error | Mixed form collection and DTO |
| AL1103 | Error | Unsupported form type |
| AL1104 | Error | Form and body conflict |
| AL1105 | Off | Missing resilience configuration |
| AL1106 | Off | Missing health checks |
| AL1107 | Off | Consider using configuration for connection string |
| AL1108 | Off | Missing service discovery |
| AL1109 | Warning | Avoid Task.Run in ASP.NET Core request handlers |

### Roslyn Utilities helper API (`AL1200..1220`)

| ID | State | Title |
|---|---|---|
| AL1200 | Off | Use IsEqualTo extension |
| AL1201 | Off | Use HasAttribute extension |
| AL1202 | Off | Use type hierarchy extension |
| AL1203 | Off | Use operation extension |
| AL1204 | Off | Use OrEmpty extension |
| AL1205 | Off | Use ToImmutableArrayOrEmpty extension |
| AL1206 | Off | Use WhereNotNull extension |
| AL1207 | Off | Use symbol display string extension |
| AL1208 | Off | Use null-guard helper |
| AL1209 | Off | Use TryParse extension |
| AL1210 | Off | Use StringComparison extension |
| AL1211 | Off | Use attribute argument extraction extension |
| AL1212 | Off | Use null-or-empty guard helper |
| AL1213 | Off | Use null-or-whitespace guard helper |
| AL1214 | Off | Use zero-guard helper |
| AL1215 | Off | Use non-negative guard helper |
| AL1216 | Off | Use positive-guard helper |
| AL1217 | Off | Use empty-guid guard helper |
| AL1218 | Off | Use defined-enum guard helper |
| AL1219 | Off | Use *Any* string comparison extension |
| AL1220 | Off | Use Guard.* helpers instead of throw helpers |

### Async / threading / reliability (`AL1300..1314`)

| ID | State | Title |
|---|---|---|
| AL1300 | Warning | Avoid async void methods |
| AL1301 | Warning | Avoid lock on 'this' |
| AL1302 | Warning | Avoid lock on typeof(T) |
| AL1303 | Warning | Avoid lock on string |
| AL1304 | Warning | Prefer 'await using' for IAsyncDisposable |
| AL1305 | Warning | Avoid blocking calls in async methods |
| AL1306 | Warning | Avoid SQL string interpolation in CommandText |
| AL1307 | Off | Avoid fire-and-forget task discard |
| AL1308 | Off | Prefer TryParse over Parse |
| AL1309 | Off | Empty catch block swallows exceptions |
| AL1310 | Warning | Exception details leaked in HTTP response |
| AL1311 | Off | Unnecessary LINQ materialization |
| AL1312 | Off | Read-modify-write without transaction |
| AL1313 | Off | Forward CancellationToken to invocations that support it |
| AL1314 | Off | Use Math.Round/MathF.Round overload with explicit MidpointRounding |

### AOT / trim safety (`AL1400..1409`)

| ID | State | Title |
|---|---|---|
| AL1400 | Error | Method with [AotTest] or [TrimTest] must return int |
| AL1401 | Warning | [AotTest]/[TrimTest] method should return 100 on success |
| AL1402 | Warning | [TrimSafe] code must not call methods with [RequiresUnreferencedCode] |
| AL1403 | Warning | [AotSafe] code must not call methods with [RequiresDynamicCode] |
| AL1404 | Error | [AotSafe] code must not call [AotUnsafe] code |
| AL1405 | Off | Unnecessary [AotUnsafe] attribute |
| AL1406 | Warning | Avoid 'dynamic' keyword in AOT-published code |
| AL1407 | Off | Avoid Expression.Compile() in AOT context |
| AL1408 | Off | Activator.CreateInstance is not AOT-safe |
| AL1409 | Off | Type.GetType with dynamic name is not AOT-safe |

### Roslyn-author hygiene (`AL1500..1506`)

| ID | State | Title |
|---|---|---|
| AL1500 | Warning | Closed hierarchy match is not exhaustive |
| AL1501 | Off | Avoid storing ISymbol in source generator models |
| AL1502 | Off | Use IIncrementalGenerator instead of ISourceGenerator |
| AL1503 | Off | Avoid NormalizeWhitespace in source generators |
| AL1506 | Warning | Excluded code hides untested branches |

### Package / version management (`AL1600..1606`)

| ID | State | Title |
|---|---|---|
| AL1600 | Warning | Hardcoded package version detected |
| AL1601 | Warning | Version.props not imported |
| AL1602 | Warning | Undefined version variable |
| AL1603 | Warning | Diagnostic missing from documentation |
| AL1604 | Warning | Diagnostic missing from release notes |
| AL1605 | Warning | Diagnostic documentation mismatch |
| AL1606 | Warning | Outdated MAF ecosystem package version |

### Style (`AL1700..1703`)

| ID | State | Title |
|---|---|---|
| AL1700 | Warning | Anonymous function can be made static |
| AL1701 | Warning | Avoid DateTime/DateTimeOffset time accessors |
| AL1702 | Off | Avoid legacy JSON library |
| AL1703 | Off | Use implicit type when type is apparent |


## Usage

```xml
<PackageReference Include="ANcpLua.Analyzers"
                  Version="3.0.1"
                  PrivateAssets="all"
                  IncludeAssets="analyzers; buildtransitive" />
```

`IncludeAssets="analyzers; buildtransitive"` is what makes `<AlAnalysisMode>` and the bundled editorconfig profiles flow through. Consumers of `ANcpLua.NET.Sdk` get the analyzer auto-injected and don't need this `<PackageReference>`.

## Consumer-side severity profile (`<AlAnalysisMode>`)

Switch the whole `AL10xx`–`AL17xx` band in one csproj line instead of dropping editorconfig files:

```xml
<PropertyGroup>
  <AlAnalysisMode>AllAsErrors</AlAnalysisMode>
</PropertyGroup>
```

| Value | Behavior |
|---|---|
| `Default` | Every rule in its default state: on at `warning` or `error`, off at `none`, each key with its fix line or its reason above it. Useful to reset an ambient config that says otherwise. |
| `AllAsErrors` | Every AL rule promoted to error. Use for strict CI. |
| `Disabled` | Every AL rule silenced. |
| _(unset)_ | No editorconfig injection. Inside an `ANcpLua.NET.Sdk` consumer the SDK's bundled editorconfig still applies; outside it, descriptor severities apply. |

The knob is exposed via `buildTransitive/ANcpLua.Analyzers.props` in the NuGet, which appends the matching profile from `buildTransitive/editorconfig/` to `$(EditorConfigFiles)` on restore. The name is intentionally not bare `<AnalysisMode>` — that's owned by `Microsoft.CodeAnalysis.NetAnalyzers`.

## Documentation

- **[`docs/ANcpLua.Analyzers.md`](docs/ANcpLua.Analyzers.md)** — slim index with the full catalog, configuration knob, and cross-cutting policy.
- **[`docs/rules/`](docs/rules/)** — one markdown file per rule (`ALXXXX_<SymbolicName>.md`) with severity, category, code-fix status, description, and source link. Every descriptor's `HelpLinkUri` points to its per-rule page, so IDE Quick-Fix "Show error help" lands on the focused rule, not on a multi-thousand-line aggregate. Releases up to 3.0.0 link to the pages on `main`, where a removed rule keeps a page that explains the removal; releases built by the publish workflow after that link to the pages at their own tag (`/blob/vX.Y.Z/`).
- **[`docs/ANcpLua.Analyzers.sarif`](docs/ANcpLua.Analyzers.sarif)** — SARIF v2.1.0 rule manifest for tool interop (Sonar bridges, GitHub Advanced Security uploads, IDE rule-catalog importers).
- **[`docs/editorconfig/`](docs/editorconfig/)** — three drop-in severity profiles: `Default`, `AllRulesAsErrors`, `AllRulesDisabled`. Same content ships inside the NuGet under `buildTransitive/editorconfig/` so `<AlAnalysisMode>` can pick them up.

Siblings: [ANcpLua.Roslyn.Utilities](https://github.com/ANcpLua/ANcpLua.Roslyn.Utilities) · [ANcpLua.NET.Sdk](https://github.com/ANcpLua/ANcpLua.NET.Sdk)
