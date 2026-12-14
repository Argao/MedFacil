using MedFacil.Domain.Cobrancas.Estrategias;
using MedFacil.Domain.Cobrancas.Services;
using MedFacil.Domain.Common;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Convenios;
using MedFacil.Domain.Medicos;
using MedFacil.Domain.Pacientes;
using MedFacil.Domain.Pagamentos.Services;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Application.Tests.Cobrancas;

public sealed class CenarioCobranca
{
    public CenarioCobranca()
    {
        PacienteComConvenio.ComCarteirinha(Carteirinha.Criar(SaudeMais.Id, "123456"));
    }

    public Medico Medico { get; } = MedicoDeTeste.ComExpedientePadrao();

    public Convenio SaudeMais { get; } = Convenio.Cadastrar("Saúde Mais", Dinheiro.Criar(150m));

    public Paciente PacienteComConvenio { get; } = PacienteDeTeste.Chamado("Diego Alves");

    public Paciente PacienteSemConvenio { get; } = PacienteDeTeste.Chamado("Carla Mendes");

    public ConsultaRepositoryFake Consultas { get; } = new();

    public PagamentoRepositoryFake Pagamentos { get; } = new();

    public CobrancaService Cobranca => new(Calculadora, Consultas);

    public RegistroPagamentoService RegistroPagamento => new(Pagamentos, RelogioDeTeste.NaSextaAsOito());

    private CalculadoraCobrancaContext Calculadora => new(
    [
        new CobrancaRetornoGratuitoConcreteStrategy(Consultas),
        new CobrancaConvenioConcreteStrategy(Pacientes, new ConvenioRepositoryFake().Com(SaudeMais)),
        new CobrancaParticularConcreteStrategy(new MedicoRepositoryFake().Com(Medico)),
    ]);

    private PacienteRepositoryFake Pacientes => new PacienteRepositoryFake().Com(PacienteComConvenio).Com(PacienteSemConvenio);

    public Consulta ConsultaRealizadaDe(Paciente paciente) => Adicionar(Do(paciente).Realizada().Criar());

    public Consulta RetornoGratuitoDe(Paciente paciente)
    {
        var origem = ConsultaRealizadaDe(paciente);
        var retorno = new ConsultaBuilder().RetornoDe(origem).ComInicio(origem.Periodo.Inicio.AddDays(20)).Realizada();
        return Adicionar(retorno.Criar());
    }

    public Consulta Adicionar(Consulta consulta)
    {
        Consultas.Com(consulta);
        return consulta;
    }

    public ConsultaBuilder Do(Paciente paciente) => new ConsultaBuilder().DoMedico(Medico.Id).DoPaciente(paciente.Id);
}
