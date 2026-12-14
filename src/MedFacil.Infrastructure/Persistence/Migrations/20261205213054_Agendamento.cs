using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MedFacil.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Agendamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Medicos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    DuracaoConsulta = table.Column<TimeSpan>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Medicos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pacientes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pacientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HorariosAtendimento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DiaSemana = table.Column<int>(type: "INTEGER", nullable: false),
                    HoraInicio = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    HoraFim = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    MedicoId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HorariosAtendimento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HorariosAtendimento_Medicos_MedicoId",
                        column: x => x.MedicoId,
                        principalTable: "Medicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Consultas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    PacienteId = table.Column<Guid>(type: "TEXT", nullable: false),
                    MedicoId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Inicio = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Fim = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Tipo = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    ConsultaOrigemId = table.Column<Guid>(type: "TEXT", nullable: true),
                    Situacao = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consultas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Consultas_Consultas_ConsultaOrigemId",
                        column: x => x.ConsultaOrigemId,
                        principalTable: "Consultas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Consultas_Medicos_MedicoId",
                        column: x => x.MedicoId,
                        principalTable: "Medicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Consultas_Pacientes_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Pacientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Medicos",
                columns: new[] { "Id", "DuracaoConsulta", "Nome" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new TimeSpan(0, 0, 30, 0, 0), "Dra. Ana Souza" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new TimeSpan(0, 0, 30, 0, 0), "Dr. Bruno Lima" }
                });

            migrationBuilder.InsertData(
                table: "Pacientes",
                columns: new[] { "Id", "Nome" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Carla Mendes" },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Diego Alves" },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), "Elisa Rocha" }
                });

            migrationBuilder.InsertData(
                table: "HorariosAtendimento",
                columns: new[] { "Id", "HoraFim", "HoraInicio", "DiaSemana", "MedicoId" },
                values: new object[,]
                {
                    { 1, new TimeOnly(12, 0, 0), new TimeOnly(8, 0, 0), 1, new Guid("11111111-1111-1111-1111-111111111111") },
                    { 2, new TimeOnly(18, 0, 0), new TimeOnly(14, 0, 0), 1, new Guid("11111111-1111-1111-1111-111111111111") },
                    { 3, new TimeOnly(12, 0, 0), new TimeOnly(8, 0, 0), 2, new Guid("11111111-1111-1111-1111-111111111111") },
                    { 4, new TimeOnly(18, 0, 0), new TimeOnly(14, 0, 0), 2, new Guid("11111111-1111-1111-1111-111111111111") },
                    { 5, new TimeOnly(12, 0, 0), new TimeOnly(8, 0, 0), 3, new Guid("11111111-1111-1111-1111-111111111111") },
                    { 6, new TimeOnly(18, 0, 0), new TimeOnly(14, 0, 0), 3, new Guid("11111111-1111-1111-1111-111111111111") },
                    { 7, new TimeOnly(12, 0, 0), new TimeOnly(8, 0, 0), 4, new Guid("11111111-1111-1111-1111-111111111111") },
                    { 8, new TimeOnly(18, 0, 0), new TimeOnly(14, 0, 0), 4, new Guid("11111111-1111-1111-1111-111111111111") },
                    { 9, new TimeOnly(12, 0, 0), new TimeOnly(8, 0, 0), 5, new Guid("11111111-1111-1111-1111-111111111111") },
                    { 10, new TimeOnly(18, 0, 0), new TimeOnly(14, 0, 0), 5, new Guid("11111111-1111-1111-1111-111111111111") },
                    { 11, new TimeOnly(12, 0, 0), new TimeOnly(8, 0, 0), 1, new Guid("22222222-2222-2222-2222-222222222222") },
                    { 12, new TimeOnly(18, 0, 0), new TimeOnly(14, 0, 0), 1, new Guid("22222222-2222-2222-2222-222222222222") },
                    { 13, new TimeOnly(12, 0, 0), new TimeOnly(8, 0, 0), 2, new Guid("22222222-2222-2222-2222-222222222222") },
                    { 14, new TimeOnly(18, 0, 0), new TimeOnly(14, 0, 0), 2, new Guid("22222222-2222-2222-2222-222222222222") },
                    { 15, new TimeOnly(12, 0, 0), new TimeOnly(8, 0, 0), 3, new Guid("22222222-2222-2222-2222-222222222222") },
                    { 16, new TimeOnly(18, 0, 0), new TimeOnly(14, 0, 0), 3, new Guid("22222222-2222-2222-2222-222222222222") },
                    { 17, new TimeOnly(12, 0, 0), new TimeOnly(8, 0, 0), 4, new Guid("22222222-2222-2222-2222-222222222222") },
                    { 18, new TimeOnly(18, 0, 0), new TimeOnly(14, 0, 0), 4, new Guid("22222222-2222-2222-2222-222222222222") },
                    { 19, new TimeOnly(12, 0, 0), new TimeOnly(8, 0, 0), 5, new Guid("22222222-2222-2222-2222-222222222222") },
                    { 20, new TimeOnly(18, 0, 0), new TimeOnly(14, 0, 0), 5, new Guid("22222222-2222-2222-2222-222222222222") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Consultas_ConsultaOrigemId",
                table: "Consultas",
                column: "ConsultaOrigemId");

            migrationBuilder.CreateIndex(
                name: "IX_Consultas_Inicio",
                table: "Consultas",
                column: "Inicio");

            migrationBuilder.CreateIndex(
                name: "IX_Consultas_MedicoId",
                table: "Consultas",
                column: "MedicoId");

            migrationBuilder.CreateIndex(
                name: "IX_Consultas_PacienteId",
                table: "Consultas",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_HorariosAtendimento_MedicoId",
                table: "HorariosAtendimento",
                column: "MedicoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Consultas");

            migrationBuilder.DropTable(
                name: "HorariosAtendimento");

            migrationBuilder.DropTable(
                name: "Pacientes");

            migrationBuilder.DropTable(
                name: "Medicos");
        }
    }
}
