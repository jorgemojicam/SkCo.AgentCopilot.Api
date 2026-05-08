using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using SkCo.AgentCopilot.Api.Application.Abstractions;
using SkCo.AgentCopilot.Api.Infrastructure.Configuration;
using SkCo.AgentCopilot.Api.Infrastructure.Ollama.Models;

namespace SkCo.AgentCopilot.Api.Infrastructure.Ollama;

public sealed class OllamaClient(HttpClient http, IOptions<OllamaOptions> options) : IOllamaClient
{
    private readonly OllamaOptions _options = options.Value;

    public async Task<string> ChatAsync(string userMessage, CancellationToken cancellationToken)
    {
        var request = new OllamaChatRequest(
            Model: _options.Model,
            Messages: [new OllamaMessage("user", userMessage)]);

        using var response = await http.PostAsJsonAsync("/api/chat", request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<OllamaChatResponse>(cancellationToken)
            ?? throw new InvalidOperationException("Ollama devolvió una respuesta vacía.");

        if (payload.Message is null || string.IsNullOrWhiteSpace(payload.Message.Content))
        {
            throw new InvalidOperationException("La respuesta de Ollama no incluye contenido en 'message.content'.");
        }

        return payload.Message.Content;
    }
}
