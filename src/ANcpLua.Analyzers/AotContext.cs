namespace ANcpLua.Analyzers.Analyzers;

using Microsoft.CodeAnalysis.Diagnostics;

/// <summary>
///     Detects whether the current compilation is targeting AOT — either via <c>PublishAot=true</c>
///     or <c>IsAotCompatible=true</c>. A rule whose advice is AOT-only (AL1406) gates on this;
///     firing in non-AOT projects produces noise for legitimate <c>dynamic</c> call sites (COM interop,
///     DLR, test payload shaping, JIT-only services).
/// </summary>
internal static partial class AotContext
{
    internal static bool IsAotTargeting(AnalyzerConfigOptions globalOptions) =>
        IsTrue(globalOptions, "build_property.PublishAot") ||
        IsTrue(globalOptions, "build_property.IsAotCompatible");

    private static bool IsTrue(AnalyzerConfigOptions options, string key) =>
        options.TryGetValue(key, out var value)
        && string.Equals(value, "true", System.StringComparison.OrdinalIgnoreCase);
}
