using MedFacil.Domain.Prontuarios;
using MedFacil.Domain.Prontuarios.Auditoria;

namespace MedFacil.Infrastructure.Repositories;

public sealed class ProntuarioRepositoryAuditadoConcreteDecorator(
    IProntuarioRepository repositorio,
    IAuditoriaProntuario auditoria)
    : ProntuarioRepositoryDecorator(repositorio)
{
    public override async Task<Prontuario?> ObterDoPaciente(Guid pacienteId) => await Lido(await base.ObterDoPaciente(pacienteId));

    public override async Task<Prontuario?> ObterPelaConsulta(Guid consultaId) => await Lido(await base.ObterPelaConsulta(consultaId));

    public override async Task Adicionar(Prontuario prontuario)
    {
        await base.Adicionar(prontuario);
        await auditoria.RegistrarAlteracao(prontuario);
    }

    public override async Task Atualizar(Prontuario prontuario)
    {
        await base.Atualizar(prontuario);
        await auditoria.RegistrarAlteracao(prontuario);
    }

    public override async Task Excluir(Prontuario prontuario)
    {
        await base.Excluir(prontuario);
        await auditoria.RegistrarAlteracao(prontuario);
    }

    private async Task<Prontuario?> Lido(Prontuario? prontuario)
    {
        if (prontuario is not null)
            await auditoria.RegistrarLeitura(prontuario);
        return prontuario;
    }
}
