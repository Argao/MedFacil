using MedFacil.Domain.Convenios;

namespace MedFacil.Application.Convenios;

public sealed record CarteirinhaInput(Guid ConvenioId, string Numero)
{
    public Carteirinha ParaCarteirinha() => Carteirinha.Criar(ConvenioId, Numero);
}
