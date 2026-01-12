using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GerenciamentoMigracaoMonolitoParaMS.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Projeto_Migracao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Responsavel = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OrcamentoPrevisto = table.Column<decimal>(type: "decimal(12,4)", nullable: false, defaultValue: 0m),
                    OrcamentoGasto = table.Column<decimal>(type: "decimal(12,4)", nullable: false, defaultValue: 0m),
                    DataInicio = table.Column<DateTime>(type: "Date", nullable: true),
                    DataFimPrevisto = table.Column<DateTime>(type: "Date", nullable: true),
                    DataFimEfetiva = table.Column<DateTime>(type: "Date", nullable: true),
                    Justificativa_Negocio = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Tecnologias_Backend = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Tecnologias_FrontEnd = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projeto_Migracao", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Dominio_Negocio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_Projeto_Migracao = table.Column<int>(type: "int", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Responsavel_Dominio = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status_Migracao = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dominio_Negocio", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dominio_Negocio_Projeto_Migracao_Id_Projeto_Migracao",
                        column: x => x.Id_Projeto_Migracao,
                        principalTable: "Projeto_Migracao",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Equipe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_Projeto_Migracao = table.Column<int>(type: "int", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Lider_Equipe = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipe", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Equipe_Projeto_Migracao_Id_Projeto_Migracao",
                        column: x => x.Id_Projeto_Migracao,
                        principalTable: "Projeto_Migracao",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Etapa_Migracao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_Projeto_Migracao = table.Column<int>(type: "int", nullable: false),
                    NomeEtapa = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Observacoes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataInicio = table.Column<DateTime>(type: "Date", nullable: true),
                    DataFimPrevista = table.Column<DateTime>(type: "Date", nullable: true),
                    DataFimEfetiva = table.Column<DateTime>(type: "Date", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etapa_Migracao", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Etapa_Migracao_Projeto_Migracao_Id_Projeto_Migracao",
                        column: x => x.Id_Projeto_Migracao,
                        principalTable: "Projeto_Migracao",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Metricas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_Projeto_Migracao = table.Column<int>(type: "int", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ValorMeta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ValorAtual = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Metricas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Metricas_Projeto_Migracao_Id_Projeto_Migracao",
                        column: x => x.Id_Projeto_Migracao,
                        principalTable: "Projeto_Migracao",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Objetivo_Migracao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_Projeto_Migracao = table.Column<int>(type: "int", nullable: false),
                    Titulo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Tipo = table.Column<int>(type: "int", nullable: false),
                    Prioridade = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Objetivo_Migracao", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Objetivo_Migracao_Projeto_Migracao_Id_Projeto_Migracao",
                        column: x => x.Id_Projeto_Migracao,
                        principalTable: "Projeto_Migracao",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Membro_Equipe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdEquipe = table.Column<int>(type: "int", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Posicao = table.Column<int>(type: "int", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Telefone = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Membro_Equipe", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Membro_Equipe_Equipe_IdEquipe",
                        column: x => x.IdEquipe,
                        principalTable: "Equipe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Microservico",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_Projeto_Migracao = table.Column<int>(type: "int", nullable: false),
                    EquipeResponsavelId = table.Column<int>(type: "int", nullable: false),
                    Dominio_Negocio_Id = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    RepositorioCodigo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Tecnologias = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DataPrevisaoConclusao = table.Column<DateTime>(type: "Date", nullable: true),
                    DataConclusao = table.Column<DateTime>(type: "Date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Microservico", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Microservico_Dominio_Negocio_Dominio_Negocio_Id",
                        column: x => x.Dominio_Negocio_Id,
                        principalTable: "Dominio_Negocio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Microservico_Equipe_EquipeResponsavelId",
                        column: x => x.EquipeResponsavelId,
                        principalTable: "Equipe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Microservico_Projeto_Migracao_Id_Projeto_Migracao",
                        column: x => x.Id_Projeto_Migracao,
                        principalTable: "Projeto_Migracao",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dominio_Negocio_Id_Projeto_Migracao",
                table: "Dominio_Negocio",
                column: "Id_Projeto_Migracao");

            migrationBuilder.CreateIndex(
                name: "IX_Equipe_Id_Projeto_Migracao",
                table: "Equipe",
                column: "Id_Projeto_Migracao");

            migrationBuilder.CreateIndex(
                name: "IX_Etapa_Migracao_Id_Projeto_Migracao",
                table: "Etapa_Migracao",
                column: "Id_Projeto_Migracao");

            migrationBuilder.CreateIndex(
                name: "IX_Membro_Equipe_IdEquipe",
                table: "Membro_Equipe",
                column: "IdEquipe");

            migrationBuilder.CreateIndex(
                name: "IX_Metricas_Id_Projeto_Migracao",
                table: "Metricas",
                column: "Id_Projeto_Migracao");

            migrationBuilder.CreateIndex(
                name: "IX_Microservico_Dominio_Negocio_Id",
                table: "Microservico",
                column: "Dominio_Negocio_Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Microservico_EquipeResponsavelId",
                table: "Microservico",
                column: "EquipeResponsavelId");

            migrationBuilder.CreateIndex(
                name: "IX_Microservico_Id_Projeto_Migracao",
                table: "Microservico",
                column: "Id_Projeto_Migracao");

            migrationBuilder.CreateIndex(
                name: "IX_Objetivo_Migracao_Id_Projeto_Migracao",
                table: "Objetivo_Migracao",
                column: "Id_Projeto_Migracao");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Etapa_Migracao");

            migrationBuilder.DropTable(
                name: "Membro_Equipe");

            migrationBuilder.DropTable(
                name: "Metricas");

            migrationBuilder.DropTable(
                name: "Microservico");

            migrationBuilder.DropTable(
                name: "Objetivo_Migracao");

            migrationBuilder.DropTable(
                name: "Dominio_Negocio");

            migrationBuilder.DropTable(
                name: "Equipe");

            migrationBuilder.DropTable(
                name: "Projeto_Migracao");
        }
    }
}
