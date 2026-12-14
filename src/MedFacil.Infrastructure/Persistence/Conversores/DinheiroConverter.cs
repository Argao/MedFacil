using MedFacil.Domain.Common;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MedFacil.Infrastructure.Persistence.Conversores;

public sealed class DinheiroConverter() : ValueConverter<Dinheiro, decimal>(
    dinheiro => dinheiro.Valor,
    valor => Dinheiro.Criar(valor));
