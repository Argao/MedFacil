using MedFacil.Domain.Usuarios;
using Microsoft.AspNetCore.Authorization;

namespace MedFacil.API.Autorizacao;

public static class Politicas
{
    public const string Secretaria = nameof(PerfilAcesso.Secretaria);

    public const string Medico = nameof(PerfilAcesso.Medico);

    public const string Equipe = "Equipe";

    public static AuthorizationBuilder AddPoliticas(this AuthorizationBuilder autorizacao) => autorizacao
        .AddPolicy(Secretaria, politica => politica.RequireRole(Secretaria))
        .AddPolicy(Medico, politica => politica.RequireRole(Medico))
        .AddPolicy(Equipe, politica => politica.RequireRole(Secretaria, Medico));
}
