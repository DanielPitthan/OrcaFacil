using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using OrcaFacil.Core.Data;

#nullable disable

namespace OrcaFacil.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoverAtivos : Migration, IEfeitosDeclaradosMigration
    {
        /// <summary>
        /// Colunas que o rebuild de Transacoes remove por SQL cru. O verificador de
        /// integridade lê esta declaração para não acusar de "pela metade" as
        /// migrations antigas que criaram essas colunas.
        /// </summary>
        internal static readonly (string Tabela, string Coluna)[] ColunasRemovidasNoRebuild =
        [
            ("Transacoes", "OperacaoAtivoId"),
            ("Transacoes", "OperacaoRendaFixaId"),
            ("Transacoes", "ProventoId")
        ];

        IEnumerable<(string Tabela, string Coluna)> IEfeitosDeclaradosMigration.ColunasRemovidasPorSql
            => ColunasRemovidasNoRebuild;

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Os três índices únicos das colunas de Ativos caem como operação do builder:
            // o SQLite aceita DROP INDEX e o verificador de integridade registra a remoção.
            migrationBuilder.DropIndex(
                name: "IX_Transacoes_OperacaoAtivoId",
                table: "Transacoes");

            migrationBuilder.DropIndex(
                name: "IX_Transacoes_OperacaoRendaFixaId",
                table: "Transacoes");

            migrationBuilder.DropIndex(
                name: "IX_Transacoes_ProventoId",
                table: "Transacoes");

            // SQLite não remove coluna com FK: a saída é recriar Transacoes sem as colunas
            // de Ativos e copiar os dados. O rebuild roda fora da transação do EF porque
            // PRAGMA foreign_keys não muda dentro de transação: com a FK ligada, o
            // DROP TABLE faria um DELETE implícito que dispararia o cascade de
            // ItensLancamento. Com a FK desligada, DROP + RENAME entram na mesma
            // transação: morrer no meio desfaz a troca e a tentativa seguinte refaz do
            // zero (DROP IF EXISTS da cópia, CREATE INDEX IF NOT EXISTS). A auto-FK já
            // nasce apontando para o nome final "Transacoes", porque com a FK desligada
            // o RENAME não reescreve referências. As 7 DropTable do fim ficam na
            // transação do EF junto com o insert no __EFMigrationsHistory: ou tudo
            // confirma, ou a migration inteira é repetida.
            migrationBuilder.Sql("""
                DROP TABLE IF EXISTS "Transacoes_sem_ativos";
                PRAGMA foreign_keys = OFF;
                """, suppressTransaction: true);

            migrationBuilder.Sql("""
                CREATE TABLE "Transacoes_sem_ativos" (
                    "Id" INTEGER NOT NULL CONSTRAINT "PK_Transacoes" PRIMARY KEY AUTOINCREMENT,
                    "Descricao" TEXT NOT NULL,
                    "Valor" TEXT NOT NULL,
                    "Data" TEXT NOT NULL,
                    "Tipo" INTEGER NOT NULL,
                    "Recorrencia" INTEGER NOT NULL,
                    "Pago" INTEGER NOT NULL,
                    "Observacao" TEXT NULL,
                    "CategoriaId" INTEGER NOT NULL,
                    "MembroFamiliaId" INTEGER NOT NULL,
                    "TransacaoOrigemId" INTEGER NULL,
                    "CartaoId" INTEGER NULL,
                    "CriadoEm" TEXT NOT NULL,
                    "AtualizadoEm" TEXT NULL,
                    CONSTRAINT "FK_Transacoes_Cartoes_CartaoId" FOREIGN KEY ("CartaoId") REFERENCES "Cartoes" ("Id") ON DELETE RESTRICT,
                    CONSTRAINT "FK_Transacoes_Categorias_CategoriaId" FOREIGN KEY ("CategoriaId") REFERENCES "Categorias" ("Id") ON DELETE RESTRICT,
                    CONSTRAINT "FK_Transacoes_MembrosFamilia_MembroFamiliaId" FOREIGN KEY ("MembroFamiliaId") REFERENCES "MembrosFamilia" ("Id") ON DELETE RESTRICT,
                    CONSTRAINT "FK_Transacoes_Transacoes_TransacaoOrigemId" FOREIGN KEY ("TransacaoOrigemId") REFERENCES "Transacoes" ("Id") ON DELETE SET NULL
                );
                """, suppressTransaction: true);

            migrationBuilder.Sql("""
                INSERT INTO "Transacoes_sem_ativos" ("Id", "Descricao", "Valor", "Data", "Tipo", "Recorrencia", "Pago", "Observacao", "CategoriaId", "MembroFamiliaId", "TransacaoOrigemId", "CartaoId", "CriadoEm", "AtualizadoEm")
                SELECT "Id", "Descricao", "Valor", "Data", "Tipo", "Recorrencia", "Pago", "Observacao", "CategoriaId", "MembroFamiliaId", "TransacaoOrigemId", "CartaoId", "CriadoEm", "AtualizadoEm"
                FROM "Transacoes"
                ORDER BY "Id";
                """, suppressTransaction: true);

            migrationBuilder.Sql("""
                BEGIN IMMEDIATE;
                DROP TABLE "Transacoes";
                ALTER TABLE "Transacoes_sem_ativos" RENAME TO "Transacoes";
                CREATE INDEX IF NOT EXISTS "IX_Transacoes_CartaoId" ON "Transacoes" ("CartaoId");
                CREATE INDEX IF NOT EXISTS "IX_Transacoes_CategoriaId" ON "Transacoes" ("CategoriaId");
                CREATE INDEX IF NOT EXISTS "IX_Transacoes_MembroFamiliaId" ON "Transacoes" ("MembroFamiliaId");
                CREATE INDEX IF NOT EXISTS "IX_Transacoes_TransacaoOrigemId" ON "Transacoes" ("TransacaoOrigemId");
                COMMIT;
                """, suppressTransaction: true);

            migrationBuilder.Sql("PRAGMA foreign_keys = ON;", suppressTransaction: true);

            migrationBuilder.DropTable(
                name: "CodigosDirpf");

            migrationBuilder.DropTable(
                name: "IrrfInformados");

            migrationBuilder.DropTable(
                name: "OperacoesAtivo");

            migrationBuilder.DropTable(
                name: "OperacoesRendaFixa");

            migrationBuilder.DropTable(
                name: "Proventos");

            migrationBuilder.DropTable(
                name: "RegrasFiscais");

            migrationBuilder.DropTable(
                name: "TitulosRendaFixa");

            migrationBuilder.DropTable(
                name: "AtivosFinanceiros");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OperacaoAtivoId",
                table: "Transacoes",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OperacaoRendaFixaId",
                table: "Transacoes",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProventoId",
                table: "Transacoes",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AtivosFinanceiros",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ativo = table.Column<bool>(type: "INTEGER", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Ticker = table.Column<string>(type: "TEXT", maxLength: 8, nullable: false, collation: "NOCASE"),
                    Tipo = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AtivosFinanceiros", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CodigosDirpf",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Codigo = table.Column<string>(type: "TEXT", maxLength: 2, nullable: false),
                    Descricao = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    EhSistema = table.Column<bool>(type: "INTEGER", nullable: false),
                    Ficha = table.Column<int>(type: "INTEGER", nullable: false),
                    Grupo = table.Column<string>(type: "TEXT", maxLength: 2, nullable: false),
                    TipoAtivo = table.Column<int>(type: "INTEGER", nullable: false),
                    Variante = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    VigenciaFim = table.Column<DateTime>(type: "TEXT", nullable: true),
                    VigenciaInicio = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CodigosDirpf", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IrrfInformados",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MembroFamiliaId = table.Column<int>(type: "INTEGER", nullable: false),
                    Ano = table.Column<int>(type: "INTEGER", nullable: false),
                    Cesta = table.Column<int>(type: "INTEGER", nullable: false),
                    Mes = table.Column<int>(type: "INTEGER", nullable: false),
                    Valor = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IrrfInformados", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IrrfInformados_MembrosFamilia_MembroFamiliaId",
                        column: x => x.MembroFamiliaId,
                        principalTable: "MembrosFamilia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegrasFiscais",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Codigo = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    EhSistema = table.Column<bool>(type: "INTEGER", nullable: false),
                    Valor = table.Column<decimal>(type: "TEXT", precision: 18, scale: 8, nullable: false),
                    VigenciaFim = table.Column<DateTime>(type: "TEXT", nullable: true),
                    VigenciaInicio = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegrasFiscais", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TitulosRendaFixa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AnoVencimento = table.Column<int>(type: "INTEGER", nullable: true),
                    Ativo = table.Column<bool>(type: "INTEGER", nullable: false),
                    Codigo = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false, collation: "NOCASE"),
                    Corretora = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false, collation: "NOCASE"),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Emissor = table.Column<string>(type: "TEXT", maxLength: 80, nullable: true),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Tipo = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TitulosRendaFixa", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OperacoesAtivo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AtivoId = table.Column<int>(type: "INTEGER", nullable: false),
                    MembroFamiliaId = table.Column<int>(type: "INTEGER", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Corretora = table.Column<string>(type: "TEXT", maxLength: 40, nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Custos = table.Column<decimal>(type: "TEXT", nullable: false),
                    Data = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DataPregao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    HashImportacao = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                    Origem = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    PrecoUnitario = table.Column<decimal>(type: "TEXT", nullable: false),
                    Quantidade = table.Column<decimal>(type: "TEXT", nullable: false),
                    Tipo = table.Column<int>(type: "INTEGER", nullable: false),
                    ValorOperacao = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperacoesAtivo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OperacoesAtivo_AtivosFinanceiros_AtivoId",
                        column: x => x.AtivoId,
                        principalTable: "AtivosFinanceiros",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OperacoesAtivo_MembrosFamilia_MembroFamiliaId",
                        column: x => x.MembroFamiliaId,
                        principalTable: "MembrosFamilia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Proventos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AtivoId = table.Column<int>(type: "INTEGER", nullable: false),
                    MembroFamiliaId = table.Column<int>(type: "INTEGER", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DataPagamento = table.Column<DateTime>(type: "TEXT", nullable: false),
                    HashImportacao = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                    Origem = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    Tipo = table.Column<int>(type: "INTEGER", nullable: false),
                    ValorLiquido = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proventos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Proventos_AtivosFinanceiros_AtivoId",
                        column: x => x.AtivoId,
                        principalTable: "AtivosFinanceiros",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Proventos_MembrosFamilia_MembroFamiliaId",
                        column: x => x.MembroFamiliaId,
                        principalTable: "MembrosFamilia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OperacoesRendaFixa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TituloRendaFixaId = table.Column<int>(type: "INTEGER", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Custos = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    Data = table.Column<DateTime>(type: "TEXT", nullable: false),
                    HashImportacao = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                    IrRetido = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    Origem = table.Column<int>(type: "INTEGER", nullable: false),
                    PrecoUnitario = table.Column<decimal>(type: "TEXT", precision: 18, scale: 8, nullable: false),
                    Quantidade = table.Column<decimal>(type: "TEXT", precision: 18, scale: 8, nullable: false),
                    Tipo = table.Column<int>(type: "INTEGER", nullable: false),
                    Valor = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperacoesRendaFixa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OperacoesRendaFixa_TitulosRendaFixa_TituloRendaFixaId",
                        column: x => x.TituloRendaFixaId,
                        principalTable: "TitulosRendaFixa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            // Sem InsertData na recriação: o modelo não tem mais as entidades dessas
            // tabelas e a geração de SQL de dados exigiria o mapeamento. Quem desce além
            // desta migration passa pelas migrations que semeiam e removem as sementes.

            migrationBuilder.CreateIndex(
                name: "IX_Transacoes_OperacaoAtivoId",
                table: "Transacoes",
                column: "OperacaoAtivoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transacoes_OperacaoRendaFixaId",
                table: "Transacoes",
                column: "OperacaoRendaFixaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transacoes_ProventoId",
                table: "Transacoes",
                column: "ProventoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AtivosFinanceiros_Ticker",
                table: "AtivosFinanceiros",
                column: "Ticker",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CodigosDirpf_Ficha_TipoAtivo_Variante_VigenciaInicio",
                table: "CodigosDirpf",
                columns: new[] { "Ficha", "TipoAtivo", "Variante", "VigenciaInicio" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IrrfInformados_MembroFamiliaId_Ano_Mes_Cesta",
                table: "IrrfInformados",
                columns: new[] { "MembroFamiliaId", "Ano", "Mes", "Cesta" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OperacoesAtivo_AtivoId_MembroFamiliaId_Data",
                table: "OperacoesAtivo",
                columns: new[] { "AtivoId", "MembroFamiliaId", "Data" });

            migrationBuilder.CreateIndex(
                name: "IX_OperacoesAtivo_HashImportacao",
                table: "OperacoesAtivo",
                column: "HashImportacao",
                unique: true,
                filter: "\"HashImportacao\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_OperacoesAtivo_MembroFamiliaId",
                table: "OperacoesAtivo",
                column: "MembroFamiliaId");

            migrationBuilder.CreateIndex(
                name: "IX_OperacoesRendaFixa_HashImportacao",
                table: "OperacoesRendaFixa",
                column: "HashImportacao",
                unique: true,
                filter: "\"HashImportacao\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_OperacoesRendaFixa_TituloRendaFixaId",
                table: "OperacoesRendaFixa",
                column: "TituloRendaFixaId");

            migrationBuilder.CreateIndex(
                name: "IX_Proventos_AtivoId",
                table: "Proventos",
                column: "AtivoId");

            migrationBuilder.CreateIndex(
                name: "IX_Proventos_HashImportacao",
                table: "Proventos",
                column: "HashImportacao",
                unique: true,
                filter: "\"HashImportacao\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Proventos_MembroFamiliaId",
                table: "Proventos",
                column: "MembroFamiliaId");

            migrationBuilder.CreateIndex(
                name: "IX_RegrasFiscais_Codigo_VigenciaInicio",
                table: "RegrasFiscais",
                columns: new[] { "Codigo", "VigenciaInicio" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TitulosRendaFixa_Codigo_Corretora",
                table: "TitulosRendaFixa",
                columns: new[] { "Codigo", "Corretora" },
                unique: true);

            // SQLite não aceita AddForeignKey fora do CREATE TABLE. Quem desce até aqui
            // fica com as colunas de FK em Transacoes sem a restrição, até as migrations
            // seguintes na descida removerem essas tabelas de novo.
        }
    }
}
