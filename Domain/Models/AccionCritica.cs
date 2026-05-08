namespace SkCo.AgentCopilot.Api.Domain.Models;

public enum TipoAccion
{
    Critico,
    Urgente,
    Tarea,
}

public sealed record AccionCritica(
    int Id,
    TipoAccion Tipo,
    string TipoLabel,
    string FechaLabel,
    string Titulo,
    string Descripcion);
