using Microsoft.AspNetCore.Http.HttpResults;
using SkCo.AgentCopilot.Api.Application.Abstractions;
using SkCo.AgentCopilot.Api.Domain.Models;

namespace SkCo.AgentCopilot.Api.Api.Endpoints;

public static class CriticalActionsEndpoints
{
    public static IEndpointRouteBuilder MapCriticalActions(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/critical-actions").WithTags("CriticalActions");

        group.MapPost("/generate", GenerateAsync)
            .WithName("GenerateCriticalActions")
            .WithSummary("Genera acciones críticas usando IA (Ollama).")
            .Produces<IReadOnlyList<AccionCritica>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status502BadGateway)
            .WithOpenApi();

        return app;
    }

    private static async Task<Results<Ok<IReadOnlyList<AccionCritica>>, ProblemHttpResult>> GenerateAsync(
        ICriticalActionsGenerator generator,
        ILoggerFactory loggerFactory,
        CancellationToken cancellationToken)
    {
        var logger = loggerFactory.CreateLogger("CriticalActionsEndpoint");
        try
        {
            var result = await generator.GenerateAsync(cancellationToken);
            return TypedResults.Ok(result);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Ollama HTTP error");
            return TypedResults.Problem(
                title: "Error contactando al proveedor de IA",
                detail: ex.Message,
                statusCode: StatusCodes.Status502BadGateway);
        }
        catch (InvalidOperationException ex)
        {
            logger.LogError(ex, "Ollama payload error");
            return TypedResults.Problem(
                title: "Respuesta de IA inválida",
                detail: ex.Message,
                statusCode: StatusCodes.Status502BadGateway);
        }
    }
}
