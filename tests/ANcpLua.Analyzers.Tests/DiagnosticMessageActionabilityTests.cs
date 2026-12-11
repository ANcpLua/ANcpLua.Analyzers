using Microsoft.CodeAnalysis.Diagnostics;
using System.Globalization;

namespace ANcpLua.Analyzers.Tests;

/// <summary>
///     Agents read diagnostics from build output and never run a code fix, so the message itself has to
///     say what to write. Each row pins the replacement text of one message that used to leave it out.
/// </summary>
public sealed partial class DiagnosticMessageActionabilityTests {
    [Theory]
    [InlineData("AL1000", "'var {0}Value = {0};'")]
    [InlineData("AL1001", "delete every pair of 'not'")]
    [InlineData("AL1002", "divide by a non-zero value")]
    [InlineData("AL1003", "'span is [1, 2, 3]'")]
    [InlineData("AL1004", "'left.SequenceEqual(right)'")]
    [InlineData("AL1006", "'XmlSchema? IXmlSerializable.GetSchema() => null;'")]
    [InlineData("AL1007", "'XmlSchema? IXmlSerializable.GetSchema() => null;'")]
    [InlineData("AL1008", "delete this call")]
    [InlineData("AL1109", "replace 'await Task.Run(() => Work())' with 'Work()'")]
    [InlineData("AL1301", "'lock (_gate)'")]
    [InlineData("AL1302", "'lock (s_gate)'")]
    [InlineData("AL1303", "'lock (_gate)'")]
    [InlineData("AL1400", "change the return type to 'int'")]
    [InlineData("AL1402", "remove [TrimSafe] from '{0}'")]
    [InlineData("AL1403", "remove [AotSafe] from '{0}'")]
    [InlineData("AL1404", "remove [AotSafe] from '{0}'")]
    [InlineData("AL1406", "Replace 'dynamic' with a static type")]
    [InlineData("AL1500", "add one switch arm, case label or Match handler for each listed type")]
    [InlineData("AL1601", "'<Import Project=\"$(MSBuildThisFileDirectory)Version.props\" />'")]
    [InlineData("AL1606", "change its version to '{2}' or newer")]
    public void MessageFormat_ShouldSayWhatToWrite(string diagnosticId, string expectedFragment) =>
        GetMessageFormat(diagnosticId).Should().Contain(expectedFragment);

    private static string GetMessageFormat(string diagnosticId) =>
        typeof(AlAnalyzer).Assembly.GetTypes()
            .Where(static t => typeof(DiagnosticAnalyzer).IsAssignableFrom(t) && !t.IsAbstract)
            .Select(static t => (DiagnosticAnalyzer)(Activator.CreateInstance(t)
                ?? throw new InvalidOperationException($"Cannot instantiate {t}")))
            .SelectMany(static analyzer => analyzer.SupportedDiagnostics)
            .First(descriptor => descriptor.Id == diagnosticId)
            .MessageFormat
            .ToString(CultureInfo.InvariantCulture);
}
