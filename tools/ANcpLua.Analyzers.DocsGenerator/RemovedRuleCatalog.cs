// Copyright (c) Alexander Nachtmann
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace ANcpLua.Analyzers.DocsGenerator;

/// <summary>A rule that shipped in a release and is no longer on main.</summary>
/// <param name="Id">The diagnostic ID, e.g. <c>AL1504</c>.</param>
/// <param name="SymbolicName">The page name the released help links use (<c>docs/rules/{Id}_{SymbolicName}.md</c>).</param>
/// <param name="Title">The rule title as released.</param>
/// <param name="LastRelease">The last package version that contains the rule.</param>
/// <param name="Reason">Why the rule was removed, one or two sentences of Markdown.</param>
/// <param name="RestoreFrom">The last commit on main that has the rule, whose files bring it back; null where none was recorded.</param>
internal sealed record RemovedRule(string Id, string SymbolicName, string Title, string LastRelease, string Reason, string? RestoreFrom = null);

// Releases up to 3.0.0 link every rule's help to docs/rules/ on main. A rule removed from main
// therefore keeps a generated page at that path, which says the rule is gone and links to the page
// as released. Every row under "### Removed Rules" in AnalyzerReleases.*.md needs an entry here;
// --check fails otherwise, so a later removal can't leave a 404 behind.
internal static class RemovedRuleCatalog
{
    // The 47 rules removed after 3.2.0: AL1700 and the 46 that were off by default, which no ANcpLua
    // repository turned on (grep of ~/RiderProjects on 2026-12-11). Their reasons are the ones the rules
    // were off for; the counts in them are from 2026-12-11, ANcpLua.Analyzers 3.1.0 with all 85 rules at
    // warning on ErrorOrX b8d4d3a, Paperless 0a87261, ANcpLua.Roslyn.Utilities f2f6789, dotcov 33cb3dc
    // and RefTrace eeb7f1f.
    private const string LastCommit = "b457a07";

    private const string OffIn320 = "It was off by default in 3.2.0, and no ANcpLua repository turned it on. Why it was off: ";

    private const string RoslynHelper =
        "Equivalent rewrite onto a helper of ANcpLua.Roslyn.Utilities; the reported code is correct.";

    private const string GuardHelper =
        "Equivalent rewrite onto the `Guard` helpers of ANcpLua.Roslyn.Utilities; the reported guard is correct.";

    public static readonly RemovedRule[] Entries =
    [
        new("AL1504", "DuckDbTableMustBePartial", "[DuckDbTable] type must be partial", "3.0.0",
            "It checked only the `[DuckDbTable]` attribute of qyl's storage layer, and qyl is no longer maintained."),
        new("AL1505", "DuckDbColumnConflictingOrdinal", "Conflicting [DuckDbColumn] ordinal values", "3.0.0",
            "It checked only the `[DuckDbColumn]` attribute of qyl's storage layer, and qyl is no longer maintained."),
        new("AL1800", "DestructiveToolMustRequireApproval", "Destructive Loom tool must require approval", "3.0.0",
            "It targeted Loom's `[LoomTool]` attribute, which nothing ships anymore."),
        new("AL1801", "ToolMustDeclareSideEffect", "Loom tool should declare its side effect", "3.0.0",
            "It targeted Loom's `[LoomTool]` attribute, which nothing ships anymore."),
        new("AL1802", "ToolMustDeclareCapability", "Loom tool should declare required capabilities", "3.0.0",
            "It targeted Loom's `[LoomTool]` attribute, which nothing ships anymore."),
        new("AL1005", "FieldNameConflictWithPrimaryConstructor", "Field name conflicts with primary constructor parameter", "3.2.0", OffIn320 + "Naming: the fix is a rename. A field that hides the parameter is valid C#, and nothing it does is wrong.", LastCommit),
        new("AL1009", "LockKeyword", "Avoid lock keyword on non-Lock types", "3.2.0", OffIn320 + "Performance preference: a `lock` on an object is correct. 6 findings in five repositories: 4 in a library that targets netstandard2.0, and 2 that lock a collection, where changing the field's type is not the fix.", LastCommit),
        new("AL1010", "PreferPatternMatching", "Prefer pattern matching for null and zero comparisons", "3.2.0", OffIn320 + "Cosmetic: `x == null` and `x is null` do the same where the rule reports, because it skips types with their own `==`. 258 findings in five repositories, such as `count == 0`.", LastCommit),
        new("AL1011", "NormalizeNullGuardStyle", "Normalize null-guard style", "3.2.0", OffIn320 + "Convention: `Throw.IfNull`, `ArgumentNullException.ThrowIfNull` and `?? throw` guard the same way; which one a project writes is its choice.", LastCommit),
        new("AL1012", "CombineDeclarationWithNullCheck", "Combine declaration with subsequent null-check", "3.2.0", OffIn320 + "Cosmetic: merging a declaration with the null-check after it changes no behaviour.", LastCommit),
        new("AL1105", "MissingResilienceConfiguration", "Missing resilience configuration", "3.2.0", OffIn320 + "Depends on intent: resilience can be set for all clients, in service defaults or in another method, which one registration does not show.", LastCommit),
        new("AL1106", "MissingHealthChecks", "Missing health checks", "3.2.0", OffIn320 + "Depends on the deployment: where a service runs decides whether it exposes health checks. 3 findings in Paperless, one of them a test host.", LastCommit),
        new("AL1107", "ConsiderConnectionString", "Consider using configuration for connection string", "3.2.0", OffIn320 + "Heuristic: the rule takes a string for a connection string by its shape, and the fix needs a configuration entry outside the code.", LastCommit),
        new("AL1108", "MissingServiceDiscovery", "Missing service discovery", "3.2.0", OffIn320 + "Depends on intent: a fixed URL of an external service is correct. The 1 finding in five repositories was RefTrace reading the .NET release index.", LastCommit),
        new("AL1200", "UseIsEqualTo", "Use IsEqualTo extension", "3.2.0", OffIn320 + RoslynHelper, LastCommit),
        new("AL1201", "UseHasAttribute", "Use HasAttribute extension", "3.2.0", OffIn320 + RoslynHelper, LastCommit),
        new("AL1202", "UseTypeHierarchy", "Use type hierarchy extension", "3.2.0", OffIn320 + RoslynHelper, LastCommit),
        new("AL1203", "UseOperationExtensions", "Use operation extension", "3.2.0", OffIn320 + RoslynHelper, LastCommit),
        new("AL1204", "UseOrEmpty", "Use OrEmpty extension", "3.2.0", OffIn320 + RoslynHelper, LastCommit),
        new("AL1205", "UseToImmutableArrayOrEmpty", "Use ToImmutableArrayOrEmpty extension", "3.2.0", OffIn320 + RoslynHelper, LastCommit),
        new("AL1206", "UseWhereNotNull", "Use WhereNotNull extension", "3.2.0", OffIn320 + RoslynHelper, LastCommit),
        new("AL1207", "UseToDisplayStringExtensions", "Use symbol display string extension", "3.2.0", OffIn320 + RoslynHelper, LastCommit),
        new("AL1208", "UseGuardNotNull", "Use null-guard helper", "3.2.0", OffIn320 + GuardHelper, LastCommit),
        new("AL1209", "UseTryParseExtensions", "Use TryParse extension", "3.2.0", OffIn320 + RoslynHelper, LastCommit),
        new("AL1210", "UseStringComparisonExtensions", "Use StringComparison extension", "3.2.0", OffIn320 + RoslynHelper, LastCommit),
        new("AL1211", "UseAttributeExtensions", "Use attribute argument extraction extension", "3.2.0", OffIn320 + RoslynHelper, LastCommit),
        new("AL1212", "UseGuardNotNullOrEmpty", "Use null-or-empty guard helper", "3.2.0", OffIn320 + GuardHelper, LastCommit),
        new("AL1213", "UseGuardNotNullOrWhiteSpace", "Use null-or-whitespace guard helper", "3.2.0", OffIn320 + GuardHelper, LastCommit),
        new("AL1214", "UseGuardNotZero", "Use zero-guard helper", "3.2.0", OffIn320 + GuardHelper, LastCommit),
        new("AL1215", "UseGuardNotNegative", "Use non-negative guard helper", "3.2.0", OffIn320 + GuardHelper, LastCommit),
        new("AL1216", "UseGuardPositive", "Use positive-guard helper", "3.2.0", OffIn320 + GuardHelper, LastCommit),
        new("AL1217", "UseGuardNotEmptyGuid", "Use empty-guid guard helper", "3.2.0", OffIn320 + GuardHelper, LastCommit),
        new("AL1218", "UseGuardDefinedEnum", "Use defined-enum guard helper", "3.2.0", OffIn320 + GuardHelper, LastCommit),
        new("AL1219", "UseStringComparisonAnyExtensions", "Use *Any* string comparison extension", "3.2.0", OffIn320 + RoslynHelper, LastCommit),
        new("AL1220", "UseGuardForThrowIf", "Use Guard.* helpers instead of throw helpers", "3.2.0", OffIn320 + GuardHelper, LastCommit),
        new("AL1307", "FireAndForgetTask", "Avoid fire-and-forget task discard", "3.2.0", OffIn320 + "Depends on intent: `_ = Task` is how code says that it does not wait for a task, and awaiting it instead changes when the caller continues.", LastCommit),
        new("AL1308", "PreferTryParse", "Prefer TryParse over Parse", "3.2.0", OffIn320 + "Depends on intent: `Parse` is right where the input is known to be valid or an exception is the wanted outcome. 13 findings in five repositories, 12 of them constants in tests and samples.", LastCommit),
        new("AL1309", "EmptyCatchBlock", "Empty catch block swallows exceptions", "3.2.0", OffIn320 + "Rider's `EmptyGeneralCatchClause` owns a `catch` of every exception. The 22 findings in five repositories all named the exception type or filtered with `when`, such as `catch (OperationCanceledException)`: code that says what it ignores.", LastCommit),
        new("AL1311", "UnnecessaryLinqMaterialization", "Unnecessary LINQ materialization", "3.2.0", OffIn320 + "Depends on intent: removing `ToList()` or `ToArray()` changes when and how often the query runs.", LastCommit),
        new("AL1312", "ReadModifyWriteWithoutTransaction", "Read-modify-write without transaction", "3.2.0", OffIn320 + "Heuristic: the rule reads method names, and a transaction that the caller opened is out of its sight.", LastCommit),
        new("AL1313", "CancellationTokenPropagation", "Forward CancellationToken to invocations that support it", "3.2.0", OffIn320 + "CA2016, on in the shared rule set, owns a call that passes no token. Beyond that the rule reports calls that pass another token on purpose, such as `StopAsync(CancellationToken.None)` in a test (48 findings in five repositories).", LastCommit),
        new("AL1314", "UseExplicitMidpointRounding", "Use Math.Round/MathF.Round overload with explicit MidpointRounding", "3.2.0", OffIn320 + "Depends on intent: which rounding mode is right is a decision of the calculation, and the rule's own fix keeps today's result.", LastCommit),
        new("AL1405", "UnnecessaryAotUnsafe", "Unnecessary [AotUnsafe] attribute", "3.2.0", OffIn320 + "Absence of evidence: the rule knows a list of AOT-unsafe patterns, and code outside that list can still need `[AotUnsafe]`.", LastCommit),
        new("AL1407", "AvoidExpressionCompile", "Avoid Expression.Compile() in AOT context", "3.2.0", OffIn320 + "Performance preference, and the fix is a redesign (a source generator or hand-written code), not a text edit.", LastCommit),
        new("AL1408", "AvoidActivatorCreateInstance", "Activator.CreateInstance is not AOT-safe", "3.2.0", OffIn320 + "Reports with or without `PublishAot`; the .NET SDK's trim and AOT analyzers own the concern where a project sets `IsAotCompatible`. 3 findings in five repositories, all in tests.", LastCommit),
        new("AL1409", "AvoidTypeGetType", "Type.GetType with dynamic name is not AOT-safe", "3.2.0", OffIn320 + "Reports with or without `PublishAot`; the .NET SDK's trim and AOT analyzers own the concern where a project sets `IsAotCompatible`. 5 findings in five repositories, all in tests and test helpers.", LastCommit),
        new("AL1501", "SymbolStoredInModel", "Avoid storing ISymbol in source generator models", "3.2.0", OffIn320 + "The rule cannot tell a generator's pipeline model from state an analyzer keeps for one compilation. The 4 findings in five repositories were caches and a visitor in ANcpLua.Roslyn.Utilities, among them `TypeCache`.", LastCommit),
        new("AL1502", "UseIncrementalGenerator", "Use IIncrementalGenerator instead of ISourceGenerator", "3.2.0", OffIn320 + "The fix is a rewrite of the generator onto the incremental pipeline, not a text edit.", LastCommit),
        new("AL1503", "NormalizeWhitespace", "Avoid NormalizeWhitespace in source generators", "3.2.0", OffIn320 + "Performance preference: `NormalizeWhitespace` produces correct source.", LastCommit),
        new("AL1700", "PreferStaticLambda", "Anonymous function can be made static", "3.2.0", "It reported every anonymous function that captures nothing at warning, and failed a consumer's gate without catching a defect: 46 findings in Paperless on 2026-12-11, once ANcpLua.NET.Sdk 6.0 no longer lowered it to a suggestion.", LastCommit),
        new("AL1702", "AvoidNewtonsoftJson", "Avoid legacy JSON library", "3.2.0", OffIn320 + "The fix is a migration, not a text edit: System.Text.Json differs from Newtonsoft.Json in naming, null handling and converters. A repository that wants the package gone bans it; ANcpLua.NET.Sdk has a banned-symbols list for that.", LastCommit),
        new("AL1703", "UseImplicitTypeWhenApparent", "Use implicit type when type is apparent", "3.2.0", OffIn320 + "Cosmetic: `var` and the written type compile to the same code.", LastCommit),
    ];

    private static readonly Regex ReleaseRow = new(@"^(AL\d{4})\s*\|", RegexOptions.Compiled);

    public static string PageFileName(RemovedRule rule) => $"{rule.Id}_{rule.SymbolicName}.md";

    // Rule IDs listed under "### Removed Rules" in AnalyzerReleases.Shipped.md and .Unshipped.md.
    public static SortedSet<string> ReadReleaseTrackingRemovals(string repoRoot)
    {
        var ids = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var name in new[] { "AnalyzerReleases.Shipped.md", "AnalyzerReleases.Unshipped.md" })
        {
            var path = Path.Combine(repoRoot, "src", RepoLayout.PackageName, name);
            if (!File.Exists(path)) continue;

            var inRemoved = false;
            foreach (var line in File.ReadLines(path))
            {
                if (line.StartsWith('#'))
                {
                    inRemoved = line.Trim() == "### Removed Rules";
                    continue;
                }
                if (inRemoved && ReleaseRow.Match(line) is { Success: true } m)
                    ids.Add(m.Groups[1].Value);
            }
        }
        return ids;
    }

    // Returns the first inconsistency, or null.
    public static string? Validate(
        string repoRoot,
        IReadOnlyList<Microsoft.CodeAnalysis.DiagnosticDescriptor> descriptors)
    {
        var active = new HashSet<string>(descriptors.Select(d => d.Id), StringComparer.Ordinal);
        var catalog = new HashSet<string>(StringComparer.Ordinal);
        foreach (var rule in Entries)
        {
            if (!catalog.Add(rule.Id))
                return $"RemovedRuleCatalog lists {rule.Id} twice.";
            if (active.Contains(rule.Id))
                return $"RemovedRuleCatalog lists {rule.Id}, but an analyzer still reports it.";
        }

        foreach (var id in ReadReleaseTrackingRemovals(repoRoot))
        {
            if (!catalog.Contains(id))
                return $"{id} is under \"### Removed Rules\" in AnalyzerReleases.*.md but has no RemovedRuleCatalog entry, so its released help link would 404.";
        }
        return null;
    }

    public static string RenderPage(RemovedRule rule)
    {
        var sb = new StringBuilder();
        var title = MarkdownFormatting.Escape(rule.Title);
        var releasedPage =
            $"https://github.com/ANcpLua/{RepoLayout.PackageName}/blob/v{rule.LastRelease}/docs/rules/{PageFileName(rule)}";

        sb.AppendLine(CultureInfo.InvariantCulture, $"# {rule.Id}: {title} (removed)");
        sb.AppendLine();
        sb.AppendLine($"<!-- <auto-generated /> This file is generated by {RepoLayout.ProjectRelativePath}. -->");
        sb.AppendLine();
        sb.AppendLine(CultureInfo.InvariantCulture, $"{RepoLayout.PackageName} {rule.LastRelease} is the last release that contains {rule.Id}; `main` no longer does. {rule.Reason}");
        sb.AppendLine();
        sb.AppendLine(CultureInfo.InvariantCulture, $"Releases up to 3.0.0 link their help to this path on `main`, so the page stays to explain the removal. The rule as released: [{rule.Id} in v{rule.LastRelease}]({releasedPage}).");
        sb.AppendLine();
        if (rule.RestoreFrom is { } commit)
        {
            sb.AppendLine(CultureInfo.InvariantCulture, $"To bring it back, copy its analyzer, code fix, tests and resources from commit [`{commit}`](https://github.com/ANcpLua/{RepoLayout.PackageName}/tree/{commit}).");
            sb.AppendLine();
        }
        sb.AppendLine("## See also");
        sb.AppendLine();
        sb.AppendLine($"- [Rule index](../{RepoLayout.PackageName}.md)");
        sb.AppendLine("- [Changelog](../../CHANGELOG.md)");
        return sb.ToString().ReplaceLineEndings("\n");
    }
}
