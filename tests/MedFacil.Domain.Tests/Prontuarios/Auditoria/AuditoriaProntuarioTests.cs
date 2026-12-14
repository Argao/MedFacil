using MedFacil.Domain.Prontuarios;
using MedFacil.Domain.Prontuarios.Auditoria;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Prontuarios.Auditoria;

public class AuditoriaProntuarioTests
{
    private readonly RegistroAcessoRepositoryFake _registros = new();

    private readonly UsuarioAtualFake _usuario = new(ProntuarioDeTeste.AnaId);

    private readonly Prontuario _prontuario = Prontuario.Abrir(Guid.NewGuid(), ProntuarioDeTeste.SegundaAsDez);

    [Fact]
    public async Task RN08_RegistraLeituraComOUsuarioAtual()
    {
        await new AuditoriaProntuario(_registros, _usuario).RegistrarLeitura(_prontuario);

        Assert.Equal(Acesso(TipoAcessoProntuario.Leitura), Assert.Single(_registros.Acessos));
    }

    [Fact]
    public async Task RN08_RegistraAlteracaoComOUsuarioAtual()
    {
        await new AuditoriaProntuario(_registros, _usuario).RegistrarAlteracao(_prontuario);

        Assert.Equal(Acesso(TipoAcessoProntuario.Alteracao), Assert.Single(_registros.Acessos));
    }

    [Fact]
    public void RegistroDeAcessoGuardaOMomento()
    {
        var registro = RegistroAcessoProntuario.Registrar(Acesso(TipoAcessoProntuario.Leitura), ProntuarioDeTeste.SegundaAsDez);

        Assert.NotEqual(Guid.Empty, registro.Id);
        Assert.Equal((_prontuario.Id, _prontuario.PacienteId, _usuario.UsuarioId), (registro.ProntuarioId, registro.PacienteId, registro.UsuarioId));
        Assert.Equal((TipoAcessoProntuario.Leitura, ProntuarioDeTeste.SegundaAsDez), (registro.Tipo, registro.Em));
    }

    private AcessoProntuario Acesso(TipoAcessoProntuario tipo) => new()
    {
        ProntuarioId = _prontuario.Id,
        PacienteId = _prontuario.PacienteId,
        UsuarioId = _usuario.UsuarioId,
        Tipo = tipo,
    };
}
