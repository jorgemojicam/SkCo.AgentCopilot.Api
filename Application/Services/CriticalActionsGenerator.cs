using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using SkCo.AgentCopilot.Api.Application.Abstractions;
using SkCo.AgentCopilot.Api.Application.Prompts;
using SkCo.AgentCopilot.Api.Domain.Models;

namespace SkCo.AgentCopilot.Api.Application.Services;

public sealed class CriticalActionsGenerator(
    IOllamaClient ollama,
    ILogger<CriticalActionsGenerator> logger)
    : ICriticalActionsGenerator
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters =
        {
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false),
        },
    };

    public async Task<IReadOnlyList<AccionCritica>> GenerateAsync(CancellationToken cancellationToken)
    {
        var raw = await ollama.ChatAsync(InvestmentAlertPrompt.Value, cancellationToken);
        var slice = ExtractJsonArray(raw);

        try
        {
            var items = JsonSerializer.Deserialize<List<AccionCritica>>(slice, JsonOptions);
            return items ?? [];
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "Failed to deserialize Ollama response. Raw payload: {Payload}", raw);
            throw new InvalidOperationException("La respuesta del modelo no pudo deserializarse a AccionCritica[].", ex);
        }
    }

    private static string ExtractJsonArray(string raw)
    {
        var cleaned = raw.AsSpan().Trim();

        if (cleaned.StartsWith("```"))
        {
            var firstNewline = cleaned.IndexOf('\n');
            if (firstNewline > 0)
            {
                cleaned = cleaned[(firstNewline + 1)..];
            }
            if (cleaned.EndsWith("```"))
            {
                cleaned = cleaned[..^3];
            }
            cleaned = cleaned.Trim();
        }

        var asString = cleaned.ToString();
        var start = asString.IndexOf('[');
        var end = asString.LastIndexOf(']');
        if (start < 0 || end <= start)
        {
            throw new InvalidOperationException("La respuesta de Ollama no contiene un arreglo JSON.");
        }

        return asString[start..(end + 1)];
    }
}
