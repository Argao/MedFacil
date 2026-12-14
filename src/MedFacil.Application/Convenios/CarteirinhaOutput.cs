using MedFacil.Domain.Convenios;

namespace MedFacil.Application.Convenios;

public sealed record CarteirinhaOutput(Guid ConvenioId, string Numero)
{
    public static CarteirinhaOutput De(Carteirinha carteirinha) => new(carteirinha.ConvenioId, carteirinha.Numero);
}
