using MedFacil.Domain.Common;
using MedFacil.Domain.Pacientes;
using MedFacil.Domain.Usuarios;

namespace MedFacil.Infrastructure.Persistence;

public static class DadosIniciais
{
    public static readonly Guid AnaSouzaId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public static readonly Guid BrunoLimaId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public static readonly Guid CarlaMendesId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

    public static readonly Guid DiegoAlvesId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

    public static readonly Guid ElisaRochaId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");

    public static readonly Guid SaudeMaisId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");

    public static readonly Guid VidaPlenaId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");

    public static readonly Guid SecretariaUsuarioId = Guid.Parse("f0000000-0000-0000-0000-000000000001");

    public static readonly Guid AnaSouzaUsuarioId = Guid.Parse("f0000000-0000-0000-0000-000000000002");

    public static readonly Guid BrunoLimaUsuarioId = Guid.Parse("f0000000-0000-0000-0000-000000000003");

    public const string SenhaHashSecretaria =
        "AQAAAAIAAYagAAAAEMSI7HBLMSu1mqSTVjlk1jbQ/Rv5ZdN0nwKjEBKBPBqFgbjoXNiZ4rU6z4ZXAO7wqw==";

    private const string SenhaHashAnaSouza =
        "AQAAAAIAAYagAAAAEM46Do0t7GCIBp80S0hVvJvoUM6ZIY7gGRB3KhHWRUqVmOemCyGP9MbOU8V/STboqQ==";

    private const string SenhaHashBrunoLima =
        "AQAAAAIAAYagAAAAEBthdCJBjk0GqfVZZEVDc8Wg/v+JqdjIJ3YLxOPzkMB5mf5zUUeQ3GeOhsyAXnpHtg==";

    public static readonly TimeSpan DuracaoConsulta = TimeSpan.FromMinutes(30);

    private static readonly DayOfWeek[] DiasUteis =
        [DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday];

    private static readonly (TimeOnly Inicio, TimeOnly Fim)[] Faixas =
        [(new TimeOnly(8, 0), new TimeOnly(12, 0)), (new TimeOnly(14, 0), new TimeOnly(18, 0))];

    public static object[] Medicos() =>
    [
        new { Id = AnaSouzaId, Nome = "Dra. Ana Souza", Especialidade = "Clínica geral", DuracaoConsulta, ValorConsulta = Dinheiro.Criar(300m) },
        new { Id = BrunoLimaId, Nome = "Dr. Bruno Lima", Especialidade = "Cardiologia", DuracaoConsulta, ValorConsulta = Dinheiro.Criar(250m) },
    ];

    public static object[] Pacientes() =>
    [
        new { Id = CarlaMendesId, Nome = "Carla Mendes", Cpf = Cpf.Criar("39053344705") },
        new { Id = DiegoAlvesId, Nome = "Diego Alves", Cpf = Cpf.Criar("45317828791") },
        new { Id = ElisaRochaId, Nome = "Elisa Rocha", Cpf = Cpf.Criar("98765432100") },
    ];

    public static object[] Convenios() =>
    [
        new { Id = SaudeMaisId, Nome = "Saúde Mais", ValorConsulta = Dinheiro.Criar(150m), Ativo = true },
        new { Id = VidaPlenaId, Nome = "Vida Plena", ValorConsulta = Dinheiro.Criar(120m), Ativo = false },
    ];

    public static object[] Carteirinhas() =>
    [
        new { PacienteId = DiegoAlvesId, ConvenioId = SaudeMaisId, Numero = "SM-000123" },
        new { PacienteId = ElisaRochaId, ConvenioId = VidaPlenaId, Numero = "VP-004567" },
    ];

    public static object[] Contatos() =>
    [
        new { PacienteId = CarlaMendesId, Telefone = "11987654321", Email = "carla.mendes@example.com" },
        new { PacienteId = DiegoAlvesId, Telefone = (string?)null, Email = "diego.alves@example.com" },
        new { PacienteId = ElisaRochaId, Telefone = "21998765432", Email = (string?)null },
    ];

    public static object[] Usuarios() =>
    [
        new { Id = SecretariaUsuarioId, Login = "secretaria", SenhaHash = SenhaHashSecretaria, Perfil = PerfilAcesso.Secretaria, MedicoId = (Guid?)null },
        new { Id = AnaSouzaUsuarioId, Login = "ana.souza", SenhaHash = SenhaHashAnaSouza, Perfil = PerfilAcesso.Medico, MedicoId = (Guid?)AnaSouzaId },
        new { Id = BrunoLimaUsuarioId, Login = "bruno.lima", SenhaHash = SenhaHashBrunoLima, Perfil = PerfilAcesso.Medico, MedicoId = (Guid?)BrunoLimaId },
    ];

    public static object[] HorariosAtendimento() =>
        HorariosDosMedicos().Select((horario, indice) => (object)new
        {
            Id = indice + 1,
            horario.MedicoId,
            horario.DiaSemana,
        }).ToArray();

    public static object[] FaixasDosHorarios() =>
        HorariosDosMedicos().Select((horario, indice) => (object)new
        {
            HorarioAtendimentoId = indice + 1,
            horario.Faixa.Inicio,
            horario.Faixa.Fim,
        }).ToArray();

    private static IEnumerable<(Guid MedicoId, DayOfWeek DiaSemana, (TimeOnly Inicio, TimeOnly Fim) Faixa)> HorariosDosMedicos() =>
        from medicoId in new[] { AnaSouzaId, BrunoLimaId }
        from dia in DiasUteis
        from faixa in Faixas
        select (medicoId, dia, faixa);
}
