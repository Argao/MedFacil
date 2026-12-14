namespace MedFacil.Domain.Lembretes;

public static class LembreteRepositoryExtensions
{
    public static Task Programar(this ILembreteRepository lembretes, ProgramacaoLembrete programacao) =>
        lembretes.Adicionar(Lembrete.Programar(programacao));

    public static async Task CancelarPendenteDaConsulta(this ILembreteRepository lembretes, Guid consultaId)
    {
        var pendente = await lembretes.ObterPendenteDaConsulta(consultaId);
        if (pendente is null)
            return;

        pendente.Cancelar();
        await lembretes.Atualizar(pendente);
    }
}
