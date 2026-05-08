using SkCo.AgentCopilot.Api.Domain.Models;

namespace SkCo.AgentCopilot.Api.Application.Abstractions;

public interface ICriticalActionsGenerator
{
    Task<IReadOnlyList<AccionCritica>> GenerateAsync(CancellationToken cancellationToken);
}
