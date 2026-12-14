using MedFacil.Domain.Common;
using MedFacil.Domain.Convenios;

namespace MedFacil.Domain.Pacientes.Services;

public sealed class CadastroPacienteService(IPacienteRepository pacientes, IConvenioRepository convenios)
    : ICadastroPacienteService
{
    public async Task<Paciente> Cadastrar(DadosPaciente dados)
    {
        var paciente = Paciente.Cadastrar(dados);
        await GarantirQueSaoAceitos(new AtualizacaoPaciente(paciente.Id, dados));
        return paciente;
    }

    public async Task<Paciente> Atualizar(AtualizacaoPaciente atualizacao)
    {
        var paciente = await pacientes.ObterPorId(atualizacao.PacienteId)
            ?? throw new EntidadeNaoEncontradaException("Paciente", atualizacao.PacienteId);
        await GarantirQueSaoAceitos(atualizacao);
        paciente.Atualizar(atualizacao.Dados);
        return paciente;
    }

    private async Task GarantirQueSaoAceitos(AtualizacaoPaciente atualizacao)
    {
        await GarantirQueOCpfEhDoProprioPaciente(atualizacao);
        await GarantirQueOConvenioEstaAtivo(atualizacao.Dados.Carteirinha);
    }

    private async Task GarantirQueOCpfEhDoProprioPaciente(AtualizacaoPaciente atualizacao)
    {
        var dono = await pacientes.IdDoCpf(atualizacao.Dados.Cpf);
        if (dono is not null && dono != atualizacao.PacienteId)
            throw new CpfJaCadastradoException(atualizacao.Dados.Cpf);
    }

    private async Task GarantirQueOConvenioEstaAtivo(Carteirinha? carteirinha)
    {
        if (carteirinha is null)
            return;
        var convenio = await convenios.ObterPorId(carteirinha.ConvenioId)
            ?? throw new ConvenioInvalidoException("O convênio da carteirinha não está cadastrado.");
        convenio.GarantirQueEstaAtivo();
    }
}
