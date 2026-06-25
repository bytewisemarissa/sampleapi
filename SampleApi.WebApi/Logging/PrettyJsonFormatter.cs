using System.Text.Json;
using Serilog.Events;
using Serilog.Formatting;
using Serilog.Formatting.Json;

namespace SampleApi.WebApi.Logging;

public class PrettyJsonFormatter : ITextFormatter
{
    private static readonly JsonFormatter Compact = new();
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public void Format(LogEvent logEvent, TextWriter output)
    {
        using var buffer = new StringWriter();
        Compact.Format(logEvent, buffer);

        using var doc = JsonDocument.Parse(buffer.ToString());
        output.WriteLine(JsonSerializer.Serialize(doc.RootElement, Options));
        output.WriteLine();
    }
}
