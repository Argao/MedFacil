using MedFacil.Domain.Prontuarios;

namespace MedFacil.Infrastructure.Repositories;

public abstract class ProntuarioRepositoryDecorator(IProntuarioRepository repositorio) : IProntuarioRepository
{
    public virtual Task<Prontuario?> ObterDoPaciente(Guid pacienteId) => repositorio.ObterDoPaciente(pacienteId);

    public virtual Task<Prontuario?> ObterPelaConsulta(Guid consultaId) => repositorio.ObterPelaConsulta(consultaId);

    public virtual Task Adicionar(Prontuario prontuario) => repositorio.Adicionar(prontuario);

    public virtual Task Atualizar(Prontuario prontuario) => repositorio.Atualizar(prontuario);

    public virtual Task Excluir(Prontuario prontuario) => repositorio.Excluir(prontuario);
}
