using System.ComponentModel.DataAnnotations;

namespace SkCo.AgentCopilot.Api.Infrastructure.Configuration;

public sealed class OllamaOptions
{
    public const string SectionName = "Ollama";

    [Required, Url]
    public string Host { get; init; } = "https://ollama.com";

    [Required]
    public string Model { get; init; } = "minimax-m2.5:cloud";

    [Required, MinLength(8)]
    public string ApiKey { get; init; } = string.Empty;

    public int TimeoutSeconds { get; init; } = 60;
}
