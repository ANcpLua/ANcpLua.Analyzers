// Copyright (c) Alexander Nachtmann
// SPDX-License-Identifier: Apache-2.0

using Microsoft.CodeAnalysis;

namespace ANcpLua.Analyzers.DocsGenerator;

/// <summary>One rule's fix line: the text edit that fixes a finding.</summary>
public sealed record RuleState(string Id, string Text);

/// <summary>
///     Every AL rule is on by default, a warning or an error whose fix an agent writes as a text edit, as the shared
///     rule set of ANcpLua.NET.Sdk has it for the compiler, the .NET analyzers and Rider (docs/specs/shared-rule-set.md
///     there). A rule that is not worth that is deleted rather than kept off or lowered to a suggestion: a finding that
///     no gate fails on and nobody has to fix would mean nothing to do (CLAUDE.md, "Rule States").
/// </summary>
/// <remarks>
///     <para>
///         A rule is on when it reports a defect or moves code toward exhaustive matching, immutability and static
///         functions; its fix is a text edit at the finding; the fix is right without knowing intent the code does
///         not show; and a run on some files reports it the same way as a run on the solution.
///     </para>
///     <para>
///         The descriptor holds the severity (<c>Warning</c> or <c>Error</c>, enabled by default); this catalog holds
///         the fix line beside it. <see cref="Validate"/> fails <c>--check</c>, which every Release build runs, when a
///         rule has no line or its descriptor is disabled, <c>Info</c> or <c>Hidden</c>. The lines go into the rule
///         pages, the index and <c>docs/editorconfig/Default.editorconfig</c>, which ships in the package.
///     </para>
/// </remarks>
public static class RuleStateCatalog
{
    public static readonly RuleState[] Entries =
    [
        Fix("AL1000", "Copy the parameter into a local or a field and assign to that copy."),
        Fix("AL1001", "Delete each pair of `not`; keep one `not` when the count is odd."),
        Fix("AL1002", "Divide by a non-zero value, or delete the division."),
        Fix("AL1003", "Write `span is \"text\"` or `span is [1, 2, 3]` (`is not` for `!=`)."),
        Fix("AL1004", "Write `left.SequenceEqual(right)` (`!left.SequenceEqual(right)` for `!=`)."),
        Fix("AL1006", "Implement it explicitly: `XmlSchema? IXmlSerializable.GetSchema() => null;`."),
        Fix("AL1007", "Write `XmlSchema? IXmlSerializable.GetSchema() => null;`."),
        Fix("AL1008", "Delete the call; where a schema is needed, put `[XmlSchemaProvider(\"MethodName\")]` on the type and call that static method."),
        Fix("AL1100", "Add `[FromForm]` to the `IFormCollection` parameter."),
        Fix("AL1101", "Keep one `[FromForm]` parameter: move the others' properties into its type, or remove them."),
        Fix("AL1102", "Keep either the `IFormCollection` parameter or the DTO parameter."),
        Fix("AL1103", "Change the parameter to a type the form binder supports (the message says what is wrong with this one), or bind it from another source."),
        Fix("AL1104", "Keep either the `[FromForm]` or the `[FromBody]` parameter."),
        Fix("AL1109", "Replace `await Task.Run(() => Work())` with `Work()` or `await WorkAsync()`."),
        Fix("AL1300", "Change the return type from `void` to `Task`."),
        Fix("AL1301", "Declare `private readonly Lock _gate = new();` (`object` before .NET 9) and write `lock (_gate)`."),
        Fix("AL1302", "Declare `private static readonly Lock s_gate = new();` (`object` before .NET 9) and write `lock (s_gate)`."),
        Fix("AL1303", "Declare `private readonly Lock _gate = new();` (`object` before .NET 9) and write `lock (_gate)`."),
        Fix("AL1304", "Write `await using` in place of `using`."),
        Fix("AL1305", "Replace the blocking call with its awaited form: `await task`, or the method's `Async` overload."),
        Fix("AL1306", "Replace each interpolated value with a parameter placeholder and add the value to the command's `Parameters`."),
        Fix("AL1310", "Return a fixed message to the client and write the exception to the log."),
        Fix("AL1400", "Change the return type to `int` and return 100 for success."),
        Fix("AL1401", "Return 100 on the success path."),
        Fix("AL1402", "Replace the call with a trim-compatible API, or remove `[TrimSafe]` from the calling method."),
        Fix("AL1403", "Replace the call with an AOT-compatible API, or remove `[AotSafe]` from the calling method."),
        Fix("AL1404", "Replace the call with an AOT-compatible API, or remove `[AotSafe]` from the calling method."),
        Fix("AL1406", "Replace `dynamic` with a static type: an interface, a generic type parameter, or a pattern match such as `if (value is KnownType typed)`."),
        Fix("AL1500", "Add one switch arm, case label or `Match` handler for each type the message lists."),
        Fix("AL1506", "Remove `[ExcludeFromCodeCoverage]`, or add a `Justification` that says why no test can run the code."),
        Fix("AL1600", "Replace the literal version with the `$(Variable)` the message names, defined in `Version.props`."),
        Fix("AL1601", "Add `<Import Project=\"$(MSBuildThisFileDirectory)Version.props\" />` inside the `<Project>` element of `Directory.Build.props`."),
        Fix("AL1602", "Define the variable in `Version.props`."),
        Fix("AL1603", "Add the diagnostic to the documentation file the message names."),
        Fix("AL1604", "Add a row for the diagnostic to `AnalyzerReleases.Unshipped.md`."),
        Fix("AL1605", "Change the documentation to the title, severity and category of the descriptor."),
        Fix("AL1606", "Change the package's version to the one the message names, or a newer one."),
        Fix("AL1701", "Replace the accessor with the call the message names, such as `TimeProvider.System.GetUtcNow()`, or with a call on an injected `TimeProvider`."),
    ];

    private static readonly Dictionary<string, RuleState> s_byId = Entries
        .GroupBy(static e => e.Id, StringComparer.Ordinal)
        .ToDictionary(static g => g.Key, static g => g.First(), StringComparer.Ordinal);

    /// <summary>The fix line of <paramref name="id"/>, or null for an id the catalog does not hold.</summary>
    public static RuleState? Find(string id) => s_byId.GetValueOrDefault(id);

    /// <summary>The severity token of a descriptor in an editorconfig file.</summary>
    public static string SeverityToken(DiagnosticDescriptor descriptor) =>
        descriptor.DefaultSeverity == DiagnosticSeverity.Error ? "error" : "warning";

    /// <summary>Returns the first place where the catalog and the descriptors disagree, or null.</summary>
    public static string? Validate(IReadOnlyList<DiagnosticDescriptor> descriptors)
    {
        if (Entries.Length != s_byId.Count)
            return "RuleStateCatalog lists a rule twice.";

        var active = new HashSet<string>(StringComparer.Ordinal);
        foreach (var d in descriptors)
        {
            active.Add(d.Id);
            if (d is not { IsEnabledByDefault: true, DefaultSeverity: DiagnosticSeverity.Warning or DiagnosticSeverity.Error })
                return $"{d.Id} is {(d.IsEnabledByDefault ? "enabled" : "disabled")} by default at {d.DefaultSeverity}. A rule is on, enabled at Warning or Error; one that is not worth that is deleted (CLAUDE.md, \"Rule States\").";

            if (Find(d.Id) is not { } state)
                return $"{d.Id} has no RuleStateCatalog entry: give it the fix line, the text edit that fixes a finding.";

            if (state.Text.Length == 0 || state.Text.Contains('\n', StringComparison.Ordinal))
                return $"The RuleStateCatalog entry of {d.Id} needs one line of text.";
        }

        foreach (var entry in Entries)
        {
            if (!active.Contains(entry.Id))
                return $"RuleStateCatalog lists {entry.Id}, which no analyzer reports.";
        }

        return null;
    }

    private static RuleState Fix(string id, string text) => new(id, text);
}
