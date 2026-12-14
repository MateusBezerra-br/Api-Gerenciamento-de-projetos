using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExoApi.Migrations
{
    public partial class BaselineProjetos : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // A tabela Projetos já existe no banco de dados.
            // Esta migration apenas registra a estrutura existente.
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Não remover a tabela existente em caso de rollback.
        }
    }
}