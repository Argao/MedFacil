namespace MedFacil.Domain.Assistente.Comandos;

public sealed record ExecucaoComando(Guid ConsultaId, DateTime Agora)
{
    public DateTime? NovoInicio { get; init; }
}
