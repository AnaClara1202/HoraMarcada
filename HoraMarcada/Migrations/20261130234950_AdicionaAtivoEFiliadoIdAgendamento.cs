using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HoraMarcada.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaAtivoEFiliadoIdAgendamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FiliadoId",
                table: "Agendamentos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Agendamentos_FiliadoId",
                table: "Agendamentos",
                column: "FiliadoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Agendamentos_Filiados_FiliadoId",
                table: "Agendamentos",
                column: "FiliadoId",
                principalTable: "Filiados",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Agendamentos_Filiados_FiliadoId",
                table: "Agendamentos");

            migrationBuilder.DropIndex(
                name: "IX_Agendamentos_FiliadoId",
                table: "Agendamentos");

            migrationBuilder.DropColumn(
                name: "FiliadoId",
                table: "Agendamentos");
        }
    }
}
