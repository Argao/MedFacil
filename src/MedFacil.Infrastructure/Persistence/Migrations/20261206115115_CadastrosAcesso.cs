using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MedFacil.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CadastrosAcesso : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Cpf",
                table: "Pacientes",
                type: "TEXT",
                maxLength: 11,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Especialidade",
                table: "Medicos",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Login = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    SenhaHash = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Perfil = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    MedicoId = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuarios_Medicos_MedicoId",
                        column: x => x.MedicoId,
                        principalTable: "Medicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "Medicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "Especialidade",
                value: "Clínica geral");

            migrationBuilder.UpdateData(
                table: "Medicos",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "Especialidade",
                value: "Cardiologia");

            migrationBuilder.UpdateData(
                table: "Pacientes",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "Cpf",
                value: "39053344705");

            migrationBuilder.UpdateData(
                table: "Pacientes",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "Cpf",
                value: "45317828791");

            migrationBuilder.UpdateData(
                table: "Pacientes",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "Cpf",
                value: "98765432100");

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "Login", "MedicoId", "Perfil", "SenhaHash" },
                values: new object[,]
                {
                    { new Guid("f0000000-0000-0000-0000-000000000001"), "secretaria", null, "Secretaria", "AQAAAAIAAYagAAAAEMSI7HBLMSu1mqSTVjlk1jbQ/Rv5ZdN0nwKjEBKBPBqFgbjoXNiZ4rU6z4ZXAO7wqw==" },
                    { new Guid("f0000000-0000-0000-0000-000000000002"), "ana.souza", new Guid("11111111-1111-1111-1111-111111111111"), "Medico", "AQAAAAIAAYagAAAAEM46Do0t7GCIBp80S0hVvJvoUM6ZIY7gGRB3KhHWRUqVmOemCyGP9MbOU8V/STboqQ==" },
                    { new Guid("f0000000-0000-0000-0000-000000000003"), "bruno.lima", new Guid("22222222-2222-2222-2222-222222222222"), "Medico", "AQAAAAIAAYagAAAAEBthdCJBjk0GqfVZZEVDc8Wg/v+JqdjIJ3YLxOPzkMB5mf5zUUeQ3GeOhsyAXnpHtg==" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pacientes_Cpf",
                table: "Pacientes",
                column: "Cpf",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Login",
                table: "Usuarios",
                column: "Login",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_MedicoId",
                table: "Usuarios",
                column: "MedicoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Pacientes_Cpf",
                table: "Pacientes");

            migrationBuilder.DropColumn(
                name: "Cpf",
                table: "Pacientes");

            migrationBuilder.DropColumn(
                name: "Especialidade",
                table: "Medicos");
        }
    }
}
