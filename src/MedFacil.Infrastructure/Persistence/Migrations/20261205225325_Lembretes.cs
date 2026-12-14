using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedFacil.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Lembretes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContatoEmail",
                table: "Pacientes",
                type: "TEXT",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContatoTelefone",
                table: "Pacientes",
                type: "TEXT",
                maxLength: 11,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Lembretes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ConsultaId = table.Column<Guid>(type: "TEXT", nullable: false),
                    EnviarEm = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Situacao = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    EnviadoEm = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lembretes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Lembretes_Consultas_ConsultaId",
                        column: x => x.ConsultaId,
                        principalTable: "Consultas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "Pacientes",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "ContatoEmail", "ContatoTelefone" },
                values: new object[] { "carla.mendes@example.com", "11987654321" });

            migrationBuilder.UpdateData(
                table: "Pacientes",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "ContatoEmail", "ContatoTelefone" },
                values: new object[] { "diego.alves@example.com", null });

            migrationBuilder.UpdateData(
                table: "Pacientes",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                columns: new[] { "ContatoEmail", "ContatoTelefone" },
                values: new object[] { null, "21998765432" });

            migrationBuilder.CreateIndex(
                name: "IX_Lembretes_ConsultaId",
                table: "Lembretes",
                column: "ConsultaId");

            migrationBuilder.CreateIndex(
                name: "IX_Lembretes_Situacao_EnviarEm",
                table: "Lembretes",
                columns: new[] { "Situacao", "EnviarEm" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Lembretes");

            migrationBuilder.DropColumn(
                name: "ContatoEmail",
                table: "Pacientes");

            migrationBuilder.DropColumn(
                name: "ContatoTelefone",
                table: "Pacientes");
        }
    }
}
