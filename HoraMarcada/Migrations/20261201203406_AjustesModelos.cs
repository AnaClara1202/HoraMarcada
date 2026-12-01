using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HoraMarcada.Migrations
{
    /// <inheritdoc />
    public partial class AjustesModelos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contatos_Pessoas_PessoaId1",
                table: "Contatos");

            migrationBuilder.DropIndex(
                name: "IX_Contatos_PessoaId1",
                table: "Contatos");

            migrationBuilder.DropColumn(
                name: "Endereco",
                table: "Estabelecimentos");

            migrationBuilder.RenameColumn(
                name: "PessoaId1",
                table: "Contatos",
                newName: "EstabelecimentoId");

            migrationBuilder.AddColumn<int>(
                name: "EnderecoId",
                table: "Pessoas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EnderecoId",
                table: "Estabelecimentos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pessoas_EnderecoId",
                table: "Pessoas",
                column: "EnderecoId");

            migrationBuilder.CreateIndex(
                name: "IX_Estabelecimentos_EnderecoId",
                table: "Estabelecimentos",
                column: "EnderecoId");

            migrationBuilder.CreateIndex(
                name: "IX_Contatos_EstabelecimentoId",
                table: "Contatos",
                column: "EstabelecimentoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Contatos_Estabelecimentos_EstabelecimentoId",
                table: "Contatos",
                column: "EstabelecimentoId",
                principalTable: "Estabelecimentos",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Estabelecimentos_Enderecos_EnderecoId",
                table: "Estabelecimentos",
                column: "EnderecoId",
                principalTable: "Enderecos",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Pessoas_Enderecos_EnderecoId",
                table: "Pessoas",
                column: "EnderecoId",
                principalTable: "Enderecos",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contatos_Estabelecimentos_EstabelecimentoId",
                table: "Contatos");

            migrationBuilder.DropForeignKey(
                name: "FK_Estabelecimentos_Enderecos_EnderecoId",
                table: "Estabelecimentos");

            migrationBuilder.DropForeignKey(
                name: "FK_Pessoas_Enderecos_EnderecoId",
                table: "Pessoas");

            migrationBuilder.DropIndex(
                name: "IX_Pessoas_EnderecoId",
                table: "Pessoas");

            migrationBuilder.DropIndex(
                name: "IX_Estabelecimentos_EnderecoId",
                table: "Estabelecimentos");

            migrationBuilder.DropIndex(
                name: "IX_Contatos_EstabelecimentoId",
                table: "Contatos");

            migrationBuilder.DropColumn(
                name: "EnderecoId",
                table: "Pessoas");

            migrationBuilder.DropColumn(
                name: "EnderecoId",
                table: "Estabelecimentos");

            migrationBuilder.RenameColumn(
                name: "EstabelecimentoId",
                table: "Contatos",
                newName: "PessoaId1");

            migrationBuilder.AddColumn<string>(
                name: "Endereco",
                table: "Estabelecimentos",
                type: "varchar(250)",
                maxLength: 250,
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
    }
}
