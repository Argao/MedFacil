using MedFacil.Domain.Common;

namespace MedFacil.Domain.Prontuarios.Auditoria;

public sealed class AuditoriaProntuario(IRegistroAcessoRepository registros, IUsuarioAtual usuarioAtual)
    : IAuditoriaProntuario
{
    public Task RegistrarLeitura(Prontuario prontuario) => Registrar(prontuario, TipoAcessoProntuario.Leitura);

    public Task RegistrarAlteracao(Prontuario prontuario) => Registrar(prontuario, TipoAcessoProntuario.Alteracao);

    private Task Registrar(Prontuario prontuario, TipoAcessoProntuario tipo) => registros.Registrar(new AcessoProntuario
    {
        ProntuarioId = prontuario.Id,
        PacienteId = prontuario.PacienteId,
        UsuarioId = usuarioAtual.UsuarioId,
        Tipo = tipo,
    });
}
