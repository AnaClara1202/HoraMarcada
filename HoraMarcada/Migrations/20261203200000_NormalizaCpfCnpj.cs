using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HoraMarcada.Migrations
{
    /// <summary>
    /// Tira a máscara (pontos, traços e barra) de CPF e CNPJ já gravados,
    /// para o índice único funcionar igual para dados antigos e novos.
    /// </summary>
    public partial class NormalizaCpfCnpj : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE Pessoas SET CPF = REPLACE(REPLACE(REPLACE(CPF, '.', ''), '-', ''), ' ', '');");

            migrationBuilder.Sql(
                "UPDATE Filiados SET CPF = REPLACE(REPLACE(REPLACE(CPF, '.', ''), '-', ''), ' ', '') WHERE CPF IS NOT NULL;");

            migrationBuilder.Sql(
                "UPDATE Filiados SET CPF = NULL WHERE CPF = '';");

            migrationBuilder.Sql(
                "UPDATE Empresas SET CNPJ = UPPER(REPLACE(REPLACE(REPLACE(REPLACE(CNPJ, '.', ''), '-', ''), '/', ''), ' ', ''));");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Não há como recolocar a máscara original; nada a desfazer.
        }
    }
}
