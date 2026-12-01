using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HoraMarcada.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaContatoLimpo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PessoaId1",
                table: "Contatos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contatos_PessoaId1",
                table: "Contatos",
                column: "PessoaId1",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Contatos_Pessoas_PessoaId1",
                table: "Contatos",
                column: "PessoaId1",
                principalTable: "Pessoas",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contatos_Pessoas_PessoaId1",
                table: "Contatos");

            migrationBuilder.DropIndex(
                name: "IX_Contatos_PessoaId1",
                table: "Contatos");

            migrationBuilder.DropColumn(
                name: "PessoaId1",
                table: "Contatos");
        }
    }
}
