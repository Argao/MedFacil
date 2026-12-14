using MedFacil.Application.Prontuarios;
using MedFacil.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.Infrastructure.Queries;

public sealed class RegistroAcessoQuery(MedFacilDbContext contexto) : IRegistroAcessoQuery
{
    public async Task<IReadOnlyList<AcessoProntuarioOutput>> DoPaciente(Guid pacienteId) =>
        await contexto.RegistrosAcessoProntuario
            .Where(registro => registro.PacienteId == pacienteId)
            .Join(contexto.Usuarios, registro => registro.UsuarioId, usuario => usuario.Id, (registro, usuario) => new AcessoProntuarioOutput
            {
                UsuarioId = registro.UsuarioId,
                Login = usuario.Login,
                Tipo = registro.Tipo.ToString(),
                Em = registro.Em,
            })
            .OrderBy(acesso => acesso.Em)
            .ToListAsync();
}
