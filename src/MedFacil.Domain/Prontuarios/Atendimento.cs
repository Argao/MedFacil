using MedFacil.Domain.Prontuarios.Situacoes;

namespace MedFacil.Domain.Prontuarios;

public sealed class Atendimento
{
    private readonly List<Adendo> _adendos = [];

    public Guid Id { get; private set; }

    public Guid ConsultaId { get; private set; }

    public Guid MedicoId { get; private set; }

    public DadosClinicos Dados { get; private set; } = null!;

    public SituacaoAtendimentoState Situacao { get; private set; } = SituacoesAtendimento.EmEdicao;

    public DateTime RegistradoEm { get; private set; }

    public DateTime? FinalizadoEm { get; private set; }

    public IReadOnlyCollection<Adendo> Adendos => _adendos.AsReadOnly();

    private Atendimento()
    {
    }

    internal static Atendimento Registrar(NovoAtendimento novo) => new()
    {
        Id = Guid.NewGuid(),
        ConsultaId = novo.Operacao.ConsultaId,
        MedicoId = novo.Operacao.MedicoId,
        Dados = novo.Dados,
        RegistradoEm = novo.Operacao.Em,
    };

    internal void Editar(EdicaoAtendimento edicao)
    {
        GarantirQueEhDoMedico(edicao.Operacao.MedicoId);
        Situacao = Situacao.Editar();
        Dados = edicao.Dados;
    }

    internal void GarantirQuePodeSerExcluido(Guid medicoId)
    {
        GarantirQueEhDoMedico(medicoId);
        Situacao.GarantirQuePodeSerExcluido();
    }

    internal void Finalizar(OperacaoAtendimento operacao)
    {
        Situacao = Situacao.Finalizar();
        FinalizadoEm = operacao.Em;
    }

    internal void AdicionarAdendo(NovoAdendo novo)
    {
        Situacao.GarantirQueAceitaAdendo();
        _adendos.Add(Adendo.Criar(novo));
    }

    private void GarantirQueEhDoMedico(Guid medicoId)
    {
        if (medicoId != MedicoId)
            throw new AtendimentoDeOutroMedicoException(ConsultaId);
    }
}
