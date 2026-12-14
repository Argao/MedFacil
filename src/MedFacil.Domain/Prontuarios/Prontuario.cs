using MedFacil.Domain.Common;
using MedFacil.Domain.Common.Eventos;

namespace MedFacil.Domain.Prontuarios;

public sealed class Prontuario : AgregadoRaizSubject
{
    public const int AnosDeGuardaObrigatoria = 20;

    private readonly List<Atendimento> _atendimentos = [];

    public Guid Id { get; private set; }

    public Guid PacienteId { get; private set; }

    public Antecedentes Antecedentes { get; private set; } = Antecedentes.Nenhum;

    public DateTime UltimoRegistroEm { get; private set; }

    public IReadOnlyCollection<Atendimento> Atendimentos => _atendimentos.AsReadOnly();

    private Prontuario()
    {
    }

    public static Prontuario Abrir(Guid pacienteId, DateTime agora) =>
        new() { Id = Guid.NewGuid(), PacienteId = pacienteId, UltimoRegistroEm = agora };

    public void AtualizarAntecedentes(Antecedentes antecedentes, DateTime agora)
    {
        Antecedentes = antecedentes;
        UltimoRegistroEm = agora;
    }

    public void RegistrarAtendimento(NovoAtendimento novo)
    {
        if (_atendimentos.Exists(atendimento => atendimento.ConsultaId == novo.Operacao.ConsultaId))
            throw new AtendimentoJaRegistradoException(novo.Operacao.ConsultaId);
        _atendimentos.Add(Atendimento.Registrar(novo));
        UltimoRegistroEm = novo.Operacao.Em;
    }

    public void EditarAtendimento(EdicaoAtendimento edicao)
    {
        AtendimentoDa(edicao.Operacao.ConsultaId).Editar(edicao);
        UltimoRegistroEm = edicao.Operacao.Em;
    }

    public void ExcluirAtendimento(OperacaoAtendimento operacao)
    {
        var atendimento = AtendimentoDa(operacao.ConsultaId);
        atendimento.GarantirQuePodeSerExcluido(operacao.MedicoId);
        _atendimentos.Remove(atendimento);
        UltimoRegistroEm = operacao.Em;
    }

    public void FinalizarAtendimento(OperacaoAtendimento operacao)
    {
        AtendimentoDa(operacao.ConsultaId).Finalizar(operacao);
        UltimoRegistroEm = operacao.Em;
    }

    public void AdicionarAdendo(NovoAdendo novo)
    {
        AtendimentoDa(novo.Operacao.ConsultaId).AdicionarAdendo(novo);
        UltimoRegistroEm = novo.Operacao.Em;
    }

    public void GarantirQuePodeSerExcluido(DateTime agora)
    {
        var liberadoEm = UltimoRegistroEm.AddYears(AnosDeGuardaObrigatoria);
        if (liberadoEm > agora)
            throw new ExclusaoProntuarioNaoPermitidaException(liberadoEm);
    }

    private Atendimento AtendimentoDa(Guid consultaId) =>
        _atendimentos.Find(atendimento => atendimento.ConsultaId == consultaId)
        ?? throw new EntidadeNaoEncontradaException("Atendimento da consulta", consultaId);
}
