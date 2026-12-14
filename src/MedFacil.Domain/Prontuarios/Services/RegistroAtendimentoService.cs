using MedFacil.Domain.Consultas;

namespace MedFacil.Domain.Prontuarios.Services;

public sealed class RegistroAtendimentoService(IConsultaRepository consultas, IProntuarioRepository prontuarios)
    : IRegistroAtendimentoService
{
    public async Task<Atendimento> Registrar(NovoAtendimento novo)
    {
        var operacao = novo.Operacao;
        var consulta = await consultas.ObterOuFalhar(operacao.ConsultaId);
        consulta.Situacao.GarantirQuePodeTerAtendimento();
        consulta.GarantirQueEhDoMedico(operacao.MedicoId);
        var existente = await prontuarios.ObterDoPaciente(consulta.PacienteId);
        var prontuario = existente ?? Prontuario.Abrir(consulta.PacienteId, operacao.Em);
        prontuario.RegistrarAtendimento(novo);
        await (existente is null ? prontuarios.Adicionar(prontuario) : prontuarios.Atualizar(prontuario));
        return prontuario.Atendimentos.Single(atendimento => atendimento.ConsultaId == operacao.ConsultaId);
    }
}
