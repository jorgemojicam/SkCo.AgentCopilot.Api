namespace SkCo.AgentCopilot.Api.Application.Abstractions;

public interface IOllamaClient
{
    Task<string> ChatAsync(string userMessage, CancellationToken cancellationToken);
}
