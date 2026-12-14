using MedFacil.Domain.Lembretes;

namespace MedFacil.Application.Lembretes;

public sealed class EnviarLembretesPendentesUseCase(ILembreteRepository lembretes, IEnvioLembreteService envio)
{
    public async Task<EnvioLembretesOutput> Executar(DateTime agora)
    {
        var canaisPorLembrete = new List<int>();
        foreach (var lembrete in await lembretes.ListarPendentesAte(agora))
            canaisPorLembrete.Add(await EnviarUm(lembrete, agora));
        return new EnvioLembretesOutput(canaisPorLembrete.Count(canais => canais > 0));
    }

    private async Task<int> EnviarUm(Lembrete lembrete, DateTime agora)
    {
        var canais = await envio.Enviar(lembrete);
        lembrete.MarcarEnviado(agora);
        await lembretes.Atualizar(lembrete);
        return canais;
    }
}
