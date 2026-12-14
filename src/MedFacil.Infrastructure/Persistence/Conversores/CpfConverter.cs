using MedFacil.Domain.Pacientes;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MedFacil.Infrastructure.Persistence.Conversores;

public sealed class CpfConverter() : ValueConverter<Cpf, string>(cpf => cpf.Numero, numero => Cpf.Criar(numero));
