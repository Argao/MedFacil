using MedFacil.Domain.Common;
using MedFacil.Domain.Prontuarios.Auditoria;
using MedFacil.Infrastructure.Persistence;

namespace MedFacil.Infrastructure.Repositories;

public sealed class RegistroAcessoRepository(MedFacilDbContext contexto, TimeProvider relogio) : IRegistroAcessoRepository
{
    public async Task Registrar(AcessoProntuario acesso)
    {
        contexto.RegistrosAcessoProntuario.Add(RegistroAcessoProntuario.Registrar(acesso, relogio.AgoraLocal()));
        await contexto.SaveChangesAsync();
    }
}
