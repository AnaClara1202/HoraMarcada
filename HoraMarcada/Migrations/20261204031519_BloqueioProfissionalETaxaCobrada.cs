using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HoraMarcada.Migrations
{
    /// <inheritdoc />
    public partial class BloqueioProfissionalETaxaCobrada : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProfissionalId",
                table: "Bloqueios",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxaCancelamentoCobrada",
                table: "Agendamentos",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bloqueios_ProfissionalId",
                table: "Bloqueios",
                column: "ProfissionalId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bloqueios_Profissionais_ProfissionalId",
                table: "Bloqueios",
                column: "ProfissionalId",
                principalTable: "Profissionais",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bloqueios_Profissionais_ProfissionalId",
                table: "Bloqueios");

            migrationBuilder.DropIndex(
                name: "IX_Bloqueios_ProfissionalId",
                table: "Bloqueios");

            migrationBuilder.DropColumn(
                name: "ProfissionalId",
                table: "Bloqueios");

            migrationBuilder.DropColumn(
                name: "TaxaCancelamentoCobrada",
                table: "Agendamentos");
        }
    }
}
