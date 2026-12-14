using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedFacil.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AssistenteAgendamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConversasAgendamento",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Telefone = table.Column<string>(type: "TEXT", maxLength: 11, nullable: false),
                    PacienteId = table.Column<Guid>(type: "TEXT", nullable: true),
                    ConsultaId = table.Column<Guid>(type: "TEXT", nullable: true),
                    ResumoPacienteNome = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    ResumoMedicoId = table.Column<Guid>(type: "TEXT", nullable: true),
                    ResumoMedicoNome = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    ResumoInicioConsulta = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Etapa = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    MotivoEncaminhamento = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    PacienteComHistoricoDeFaltas = table.Column<bool>(type: "INTEGER", nullable: false),
                    AbertaEm = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConversasAgendamento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConversasAgendamento_Consultas_ConsultaId",
                        column: x => x.ConsultaId,
                        principalTable: "Consultas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConversasAgendamento_Pacientes_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Pacientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AcoesAssistente",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Tipo = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    ExecutadaEm = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ConsultaId = table.Column<Guid>(type: "TEXT", nullable: true),
                    InicioAnterior = table.Column<DateTime>(type: "TEXT", nullable: true),
                    InicioNovo = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DesfeitaEm = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ConversaId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcoesAssistente", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AcoesAssistente_ConversasAgendamento_ConversaId",
                        column: x => x.ConversaId,
                        principalTable: "ConversasAgendamento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HorariosOferecidos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Numero = table.Column<int>(type: "INTEGER", nullable: false),
                    Inicio = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ConversaId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HorariosOferecidos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HorariosOferecidos_ConversasAgendamento_ConversaId",
                        column: x => x.ConversaId,
                        principalTable: "ConversasAgendamento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MensagensConversa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Autor = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Texto = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    Em = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ConversaId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MensagensConversa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MensagensConversa_ConversasAgendamento_ConversaId",
                        column: x => x.ConversaId,
                        principalTable: "ConversasAgendamento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AcoesAssistente_ConversaId",
                table: "AcoesAssistente",
                column: "ConversaId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversasAgendamento_ConsultaId",
                table: "ConversasAgendamento",
                column: "ConsultaId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversasAgendamento_PacienteId",
                table: "ConversasAgendamento",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversasAgendamento_Telefone",
                table: "ConversasAgendamento",
                column: "Telefone");

            migrationBuilder.CreateIndex(
                name: "IX_HorariosOferecidos_ConversaId",
                table: "HorariosOferecidos",
                column: "ConversaId");

            migrationBuilder.CreateIndex(
                name: "IX_MensagensConversa_ConversaId",
                table: "MensagensConversa",
                column: "ConversaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AcoesAssistente");

            migrationBuilder.DropTable(
                name: "HorariosOferecidos");

            migrationBuilder.DropTable(
                name: "MensagensConversa");

            migrationBuilder.DropTable(
                name: "ConversasAgendamento");
        }
    }
}
