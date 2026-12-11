// Copyright (c) Alexander Nachtmann
// SPDX-License-Identifier: Apache-2.0

using Microsoft.CodeAnalysis;

namespace ANcpLua.Analyzers.DocsGenerator;

/// <summary>One rule's state: on with the text edit that fixes a finding, or off with the reason.</summary>
public sealed record RuleState(string Id, bool IsOn, string Text);

/// <summary>
///     The two states of the AL rules, as the shared rule set of ANcpLua.NET.Sdk has them for the compiler, the
///     .NET analyzers and Rider (docs/specs/shared-rule-set.md there). A rule is on, a warning or an error whose
///     fix an agent writes as a text edit, or off, disabled by default with the reason. No rule is a suggestion:
///     a finding that no gate fails on and nobody has to fix would be a third answer.
/// </summary>
/// <remarks>
///     <para>
///         A rule is on when it reports a defect or moves code toward exhaustive matching, immutability and static
///         functions; its fix is a text edit at the finding; the fix is right without knowing intent the code does
///         not show; and a run on some files reports it the same way as a run on the solution. A rule that fails one
///         of these is off, and its reason says which.
///     </para>
///     <para>
///         The descriptor holds the state (<c>isEnabledByDefault</c>, and <c>Warning</c> or <c>Error</c>); this
///         catalog holds the line beside it. <see cref="Validate"/> fails <c>--check</c>, which every Release build
///         runs, when the two disagree or a rule has no entry. The lines go into the rule pages, the index and
///         <c>docs/editorconfig/Default.editorconfig</c>, which ships in the package.
///     </para>
///     <para>
///         Counts in the reasons are from 2026-12-11: ANcpLua.Analyzers 3.1.0 with all 85 rules at <c>warning</c>
///         on ErrorOrX <c>b8d4d3a</c>, Paperless <c>0a87261</c>, ANcpLua.Roslyn.Utilities <c>f2f6789</c>, dotcov
///         <c>33cb3dc</c> and RefTrace <c>eeb7f1f</c>, 1,688 findings in all.
///     </para>
/// </remarks>
public static class RuleStateCatalog
{
    private const string RoslynHelper =
        "Equivalent rewrite onto a helper of ANcpLua.Roslyn.Utilities; the reported code is correct.";

    private const string GuardHelper =
        "Equivalent rewrite onto the `Guard` helpers of ANcpLua.Roslyn.Utilities; the reported guard is correct.";

    public static readonly RuleState[] Entries =
    [
        Fix("AL1000", "Copy the parameter into a local or a field and assign to that copy."),
        Fix("AL1001", "Delete each pair of `not`; keep one `not` when the count is odd."),
        Fix("AL1002", "Divide by a non-zero value, or delete the division."),
        Fix("AL1003", "Write `span is \"text\"` or `span is [1, 2, 3]` (`is not` for `!=`)."),
        Fix("AL1004", "Write `left.SequenceEqual(right)` (`!left.SequenceEqual(right)` for `!=`)."),
        Off("AL1005", "Naming: the fix is a rename. A field that hides the parameter is valid C#, and nothing it does is wrong."),
        Fix("AL1006", "Implement it explicitly: `XmlSchema? IXmlSerializable.GetSchema() => null;`."),
        Fix("AL1007", "Write `XmlSchema? IXmlSerializable.GetSchema() => null;`."),
        Fix("AL1008", "Delete the call; where a schema is needed, put `[XmlSchemaProvider(\"MethodName\")]` on the type and call that static method."),
        Off("AL1009", "Performance preference: a `lock` on an object is correct. 6 findings in five repositories: 4 in a library that targets netstandard2.0, and 2 that lock a collection, where changing the field's type is not the fix."),
        Off("AL1010", "Cosmetic: `x == null` and `x is null` do the same where the rule reports, because it skips types with their own `==`. 258 findings in five repositories, such as `count == 0`."),
        Off("AL1011", "Convention: `Throw.IfNull`, `ArgumentNullException.ThrowIfNull` and `?? throw` guard the same way; which one a project writes is its choice."),
        Off("AL1012", "Cosmetic: merging a declaration with the null-check after it changes no behaviour."),
        Fix("AL1100", "Add `[FromForm]` to the `IFormCollection` parameter."),
        Fix("AL1101", "Keep one `[FromForm]` parameter: move the others' properties into its type, or remove them."),
        Fix("AL1102", "Keep either the `IFormCollection` parameter or the DTO parameter."),
        Fix("AL1103", "Change the parameter to a type the form binder supports (the message says what is wrong with this one), or bind it from another source."),
        Fix("AL1104", "Keep either the `[FromForm]` or the `[FromBody]` parameter."),
        Off("AL1105", "Depends on intent: resilience can be set for all clients, in service defaults or in another method, which one registration does not show."),
        Off("AL1106", "Depends on the deployment: where a service runs decides whether it exposes health checks. 3 findings in Paperless, one of them a test host."),
        Off("AL1107", "Heuristic: the rule takes a string for a connection string by its shape, and the fix needs a configuration entry outside the code."),
        Off("AL1108", "Depends on intent: a fixed URL of an external service is correct. The 1 finding in five repositories was RefTrace reading the .NET release index."),
        Fix("AL1109", "Replace `await Task.Run(() => Work())` with `Work()` or `await WorkAsync()`."),
        Off("AL1200", RoslynHelper),
        Off("AL1201", RoslynHelper),
        Off("AL1202", RoslynHelper),
        Off("AL1203", RoslynHelper),
        Off("AL1204", RoslynHelper),
        Off("AL1205", RoslynHelper),
        Off("AL1206", RoslynHelper),
        Off("AL1207", RoslynHelper),
        Off("AL1208", GuardHelper),
        Off("AL1209", RoslynHelper),
        Off("AL1210", RoslynHelper),
        Off("AL1211", RoslynHelper),
        Off("AL1212", GuardHelper),
        Off("AL1213", GuardHelper),
        Off("AL1214", GuardHelper),
        Off("AL1215", GuardHelper),
        Off("AL1216", GuardHelper),
        Off("AL1217", GuardHelper),
        Off("AL1218", GuardHelper),
        Off("AL1219", RoslynHelper),
        Off("AL1220", GuardHelper),
        Fix("AL1300", "Change the return type from `void` to `Task`."),
        Fix("AL1301", "Declare `private readonly Lock _gate = new();` (`object` before .NET 9) and write `lock (_gate)`."),
        Fix("AL1302", "Declare `private static readonly Lock s_gate = new();` (`object` before .NET 9) and write `lock (s_gate)`."),
        Fix("AL1303", "Declare `private readonly Lock _gate = new();` (`object` before .NET 9) and write `lock (_gate)`."),
        Fix("AL1304", "Write `await using` in place of `using`."),
        Fix("AL1305", "Replace the blocking call with its awaited form: `await task`, or the method's `Async` overload."),
        Fix("AL1306", "Replace each interpolated value with a parameter placeholder and add the value to the command's `Parameters`."),
        Off("AL1307", "Depends on intent: `_ = Task` is how code says that it does not wait for a task, and awaiting it instead changes when the caller continues."),
        Off("AL1308", "Depends on intent: `Parse` is right where the input is known to be valid or an exception is the wanted outcome. 13 findings in five repositories, 12 of them constants in tests and samples."),
        Off("AL1309", "Rider's `EmptyGeneralCatchClause` owns a `catch` of every exception. The 22 findings in five repositories all named the exception type or filtered with `when`, such as `catch (OperationCanceledException)`: code that says what it ignores."),
        Fix("AL1310", "Return a fixed message to the client and write the exception to the log."),
        Off("AL1311", "Depends on intent: removing `ToList()` or `ToArray()` changes when and how often the query runs."),
        Off("AL1312", "Heuristic: the rule reads method names, and a transaction that the caller opened is out of its sight."),
        Off("AL1313", "CA2016, on in the shared rule set, owns a call that passes no token. Beyond that the rule reports calls that pass another token on purpose, such as `StopAsync(CancellationToken.None)` in a test (48 findings in five repositories)."),
        Off("AL1314", "Depends on intent: which rounding mode is right is a decision of the calculation, and the rule's own fix keeps today's result."),
        Fix("AL1400", "Change the return type to `int` and return 100 for success."),
        Fix("AL1401", "Return 100 on the success path."),
        Fix("AL1402", "Replace the call with a trim-compatible API, or remove `[TrimSafe]` from the calling method."),
        Fix("AL1403", "Replace the call with an AOT-compatible API, or remove `[AotSafe]` from the calling method."),
        Fix("AL1404", "Replace the call with an AOT-compatible API, or remove `[AotSafe]` from the calling method."),
        Off("AL1405", "Absence of evidence: the rule knows a list of AOT-unsafe patterns, and code outside that list can still need `[AotUnsafe]`."),
        Fix("AL1406", "Replace `dynamic` with a static type: an interface, a generic type parameter, or a pattern match such as `if (value is KnownType typed)`."),
        Off("AL1407", "Performance preference, and the fix is a redesign (a source generator or hand-written code), not a text edit."),
        Off("AL1408", "Reports with or without `PublishAot`; the .NET SDK's trim and AOT analyzers own the concern where a project sets `IsAotCompatible`. 3 findings in five repositories, all in tests."),
        Off("AL1409", "Reports with or without `PublishAot`; the .NET SDK's trim and AOT analyzers own the concern where a project sets `IsAotCompatible`. 5 findings in five repositories, all in tests and test helpers."),
        Fix("AL1500", "Add one switch arm, case label or `Match` handler for each type the message lists."),
        Off("AL1501", "The rule cannot tell a generator's pipeline model from state an analyzer keeps for one compilation. The 4 findings in five repositories were caches and a visitor in ANcpLua.Roslyn.Utilities, among them `TypeCache`."),
        Off("AL1502", "The fix is a rewrite of the generator onto the incremental pipeline, not a text edit."),
        Off("AL1503", "Performance preference: `NormalizeWhitespace` produces correct source."),
        Fix("AL1506", "Remove `[ExcludeFromCodeCoverage]`, or add a `Justification` that says why no test can run the code."),
        Fix("AL1600", "Replace the literal version with the `$(Variable)` the message names, defined in `Version.props`."),
        Fix("AL1601", "Add `<Import Project=\"$(MSBuildThisFileDirectory)Version.props\" />` inside the `<Project>` element of `Directory.Build.props`."),
        Fix("AL1602", "Define the variable in `Version.props`."),
        Fix("AL1603", "Add the diagnostic to the documentation file the message names."),
        Fix("AL1604", "Add a row for the diagnostic to `AnalyzerReleases.Unshipped.md`."),
        Fix("AL1605", "Change the documentation to the title, severity and category of the descriptor."),
        Fix("AL1606", "Change the package's version to the one the message names, or a newer one."),
        Fix("AL1700", "Add `static` in front of the anonymous function."),
        Fix("AL1701", "Replace the accessor with the call the message names, such as `TimeProvider.System.GetUtcNow()`, or with a call on an injected `TimeProvider`."),
        Off("AL1702", "The fix is a migration, not a text edit: System.Text.Json differs from Newtonsoft.Json in naming, null handling and converters. A repository that wants the package gone bans it; ANcpLua.NET.Sdk has a banned-symbols list for that."),
        Off("AL1703", "Cosmetic: `var` and the written type compile to the same code."),
    ];

    private static readonly Dictionary<string, RuleState> s_byId = Entries
        .GroupBy(static e => e.Id, StringComparer.Ordinal)
        .ToDictionary(static g => g.Key, static g => g.First(), StringComparer.Ordinal);

    /// <summary>The state of <paramref name="id"/>, or null for an id the catalog does not hold.</summary>
    public static RuleState? Find(string id) => s_byId.GetValueOrDefault(id);

    /// <summary><c>Fix</c> for a rule that is on, <c>Off</c> for one that is off: the label of its line.</summary>
    public static string Label(RuleState state) => state.IsOn ? "Fix" : "Off";

    /// <summary>The severity token of a descriptor in an editorconfig file: <c>none</c> for a rule that is off.</summary>
    public static string SeverityToken(DiagnosticDescriptor descriptor) => descriptor switch
    {
        { IsEnabledByDefault: false } => "none",
        { DefaultSeverity: DiagnosticSeverity.Error } => "error",
        _ => "warning",
    };

    /// <summary>Returns the first place where the catalog and the descriptors disagree, or null.</summary>
    public static string? Validate(IReadOnlyList<DiagnosticDescriptor> descriptors)
    {
        if (Entries.Length != s_byId.Count)
            return "RuleStateCatalog lists a rule twice.";

        var active = new HashSet<string>(StringComparer.Ordinal);
        foreach (var d in descriptors)
        {
            active.Add(d.Id);
            if (Find(d.Id) is not { } state)
                return $"{d.Id} has no RuleStateCatalog entry: give it a fix line (on) or a reason (off).";

            if (state.Text.Length == 0 || state.Text.Contains('\n', StringComparison.Ordinal))
                return $"The RuleStateCatalog entry of {d.Id} needs one line of text.";

            var isOn = d is { IsEnabledByDefault: true, DefaultSeverity: DiagnosticSeverity.Warning or DiagnosticSeverity.Error };
            var isOff = d is { IsEnabledByDefault: false, DefaultSeverity: DiagnosticSeverity.Warning };
            if (!isOn && !isOff)
                return $"{d.Id} is {(d.IsEnabledByDefault ? "enabled" : "disabled")} by default at {d.DefaultSeverity}. A rule is on (enabled, Warning or Error) or off (disabled, Warning); there is no suggestion.";

            if (state.IsOn != isOn)
                return $"{d.Id} is {(isOn ? "on" : "off")} in its descriptor and {(state.IsOn ? "on" : "off")} in RuleStateCatalog.";
        }

        foreach (var entry in Entries)
        {
            if (!active.Contains(entry.Id))
                return $"RuleStateCatalog lists {entry.Id}, which no analyzer reports.";
        }

        return null;
    }

    private static RuleState Fix(string id, string text) => new(id, true, text);

    private static RuleState Off(string id, string reason) => new(id, false, reason);
}
