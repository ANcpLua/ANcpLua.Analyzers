// Copyright (c) Alexander Nachtmann
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Immutable;
using System.Text.RegularExpressions;

namespace ANcpLua.Analyzers.DocsGenerator;

// AL0xxx -> AL1xxx rename map from the 2.0.0 break. Documentation only: consumed by the docs
// generator under tools/ and does NOT ship in the runtime analyzer DLL. The 2.0.1 analyzer no
// longer emits AL0xxx, so no runtime code needs the old IDs; this exists purely so the generated
// migration-catalog markdown can tell consumers "your editorconfig says AL0001 -- that's now AL1000".
// If a follow-up diagnostic ever warns on stale dotnet_diagnostic.AL0xxx.severity entries, this
// catalog moves to src/ANcpLua.Analyzers/ with it.
// Validate() is covered by a mandatory AnalyzerConventionTests unit test, so hand-transcription
// drift is caught at CI rather than only when --check happens to run on a dev machine.
public sealed record AlIdRename(string OldId, string NewId, string Band, string Title);

// Public (not internal) so the test project at tests/ANcpLua.Analyzers.Tests/ can
// invoke Validate() via a plain ProjectReference, without InternalsVisibleTo —
// IVT would expose this Exe assembly's internal top-level Program and collide
// with the tests project's own Program (CS0433). Public is safe because the
// tools assembly is never packed or referenced by consumers.
public static class AlIdMigrationCatalog
{
    public static readonly ImmutableArray<AlIdRename> Entries =
    [
        new("AL0001", "AL1000", "AL1000..AL1099 Correctness", "Prohibit reassignment of primary constructor parameters"),
        new("AL0002", "AL1001", "AL1000..AL1099 Correctness", "Don't repeat negated patterns"),
        new("AL0003", "AL1002", "AL1000..AL1099 Correctness", "Don't divide by constant zero"),
        new("AL0004", "AL1003", "AL1000..AL1099 Correctness", "Use pattern matching when comparing Span with constants"),
        new("AL0005", "AL1004", "AL1000..AL1099 Correctness", "Use SequenceEqual when comparing Span with non-constants"),
        new("AL0007", "AL1006", "AL1000..AL1099 Correctness", "GetSchema should be explicitly implemented"),
        new("AL0008", "AL1007", "AL1000..AL1099 Correctness", "GetSchema must return null and not be abstract"),
        new("AL0009", "AL1008", "AL1000..AL1099 Correctness", "Don't call IXmlSerializable.GetSchema"),
        new("AL0020", "AL1100", "AL1100..AL1199 ASP.NET Core", "IFormCollection requires explicit attribute"),
        new("AL0021", "AL1101", "AL1100..AL1199 ASP.NET Core", "Multiple structured form sources"),
        new("AL0022", "AL1102", "AL1100..AL1199 ASP.NET Core", "Mixed form collection and DTO"),
        new("AL0023", "AL1103", "AL1100..AL1199 ASP.NET Core", "Unsupported form type"),
        new("AL0024", "AL1104", "AL1100..AL1199 ASP.NET Core", "Form and body conflict"),
        new("AL0106", "AL1109", "AL1100..AL1199 ASP.NET Core", "Avoid Task.Run in ASP.NET Core request handlers"),
        new("AL0057", "AL1300", "AL1300..AL1399 Async / reliability", "Avoid async void methods"),
        new("AL0058", "AL1301", "AL1300..AL1399 Async / reliability", "Avoid lock on 'this'"),
        new("AL0059", "AL1302", "AL1300..AL1399 Async / reliability", "Avoid lock on typeof(T)"),
        new("AL0060", "AL1303", "AL1300..AL1399 Async / reliability", "Avoid lock on string"),
        new("AL0104", "AL1304", "AL1300..AL1399 Async / reliability", "Prefer 'await using' for IAsyncDisposable"),
        new("AL0105", "AL1305", "AL1300..AL1399 Async / reliability", "Avoid blocking calls in async methods"),
        new("AL0111", "AL1306", "AL1300..AL1399 Async / reliability", "Avoid SQL string interpolation in CommandText"),
        new("AL0116", "AL1310", "AL1300..AL1399 Async / reliability", "Exception details leaked in HTTP response"),
        new("AL0041", "AL1400", "AL1400..AL1499 AOT / trim", "Method with [AotTest] or [TrimTest] must return int"),
        new("AL0042", "AL1401", "AL1400..AL1499 AOT / trim", "[AotTest]/[TrimTest] method should return 100 on success"),
        new("AL0043", "AL1402", "AL1400..AL1499 AOT / trim", "[TrimSafe] code must not call methods with [RequiresUnreferencedCode]"),
        new("AL0044", "AL1403", "AL1400..AL1499 AOT / trim", "[AotSafe] code must not call methods with [RequiresDynamicCode]"),
        new("AL0052", "AL1404", "AL1400..AL1499 AOT / trim", "[AotSafe] code must not call [AotUnsafe] code"),
        new("AL0094", "AL1406", "AL1400..AL1499 AOT / trim", "Avoid 'dynamic' keyword in AOT-published code"),
        new("AL0103", "AL1500", "AL1500..AL1599 Roslyn-author hygiene", "Closed hierarchy match is not exhaustive"),
        new("AL0017", "AL1600", "AL1600..AL1699 Package / version", "Hardcoded package version detected"),
        new("AL0018", "AL1601", "AL1600..AL1699 Package / version", "Version.props not imported"),
        new("AL0019", "AL1602", "AL1600..AL1699 Package / version", "Undefined version variable"),
        new("AL0054", "AL1603", "AL1600..AL1699 Package / version", "Diagnostic missing from documentation"),
        new("AL0055", "AL1604", "AL1600..AL1699 Package / version", "Diagnostic missing from release notes"),
        new("AL0056", "AL1605", "AL1600..AL1699 Package / version", "Diagnostic documentation mismatch"),
        new("AL0127", "AL1606", "AL1600..AL1699 Package / version", "Outdated MAF ecosystem package version"),
        new("AL0026", "AL1701", "AL1700..AL1799 Style", "Avoid DateTime/DateTimeOffset time accessors"),
    ];

    private static readonly Regex NewIdRegex = new(@"^AL1[0-8]\d{2}$", RegexOptions.Compiled);
    private static readonly Regex OldIdRegex = new(@"^AL\d{4}$", RegexOptions.Compiled);

    // Structural invariants. No hardcoded ExpectedCount: count is a consequence of the
    // safety properties below, not a property worth asserting.
    public static void Validate()
    {
        if (Entries.IsDefaultOrEmpty)
            throw new InvalidOperationException("AlIdMigrationCatalog.Entries must be populated.");

        var dupOld = Entries.GroupBy(e => e.OldId, StringComparer.Ordinal)
                            .FirstOrDefault(g => g.Count() > 1);
        if (dupOld is not null)
            throw new InvalidOperationException($"Duplicate OldId in catalog: {dupOld.Key}");

        var dupNew = Entries.GroupBy(e => e.NewId, StringComparer.Ordinal)
                            .FirstOrDefault(g => g.Count() > 1);
        if (dupNew is not null)
            throw new InvalidOperationException($"Duplicate NewId in catalog: {dupNew.Key}");

        // Post-renumber band: AL1000..AL1899 (9 bands of 100, per renumber-plan §1).
        // Sibling packages (AotReflection, ExtensibleEnumMirror, DiscriminatedUnion)
        // own slots inside AL0xxx — a leak into NewId means the renumber regressed.
        var badNew = Entries.FirstOrDefault(e => !NewIdRegex.IsMatch(e.NewId));
        if (badNew is not null)
            throw new InvalidOperationException(
                $"NewId {badNew.NewId} (was {badNew.OldId}) violates ^AL1[0-8]\\d{{2}}$.");

        var badOld = Entries.FirstOrDefault(e => !OldIdRegex.IsMatch(e.OldId));
        if (badOld is not null)
            throw new InvalidOperationException(
                $"OldId {badOld.OldId} violates ^AL\\d{{4}}$.");
    }
}
