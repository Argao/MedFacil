using MedFacil.Domain.Prontuarios;
using MedFacil.Domain.Prontuarios.Services;

namespace MedFacil.Application.Prontuarios;

public sealed class RegistrarAtendimentoUseCase(IRegistroAtendimentoService registro, IContextoAtendimento contexto)
{
    public async Task<AtendimentoOutput> Executar(AtendimentoInput entrada)
    {
        var novo = new NovoAtendimento(contexto.Operacao(entrada.ConsultaId), entrada.Dados.ParaDados());
        return AtendimentoOutput.De(await registro.Registrar(novo));
    }
}
