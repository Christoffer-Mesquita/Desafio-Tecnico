using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Verifica se a tabela Projetos já existe antes de criar
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Projetos')
                BEGIN
                    CREATE TABLE [Projetos] (
                        [Id] int NOT NULL IDENTITY(1,1),
                        [Nome] nvarchar(200) NOT NULL,
                        [Descricao] nvarchar(1000) NULL,
                        [DataInicio] datetime2 NOT NULL,
                        [DataFim] datetime2 NULL,
                        [Status] nvarchar(50) NOT NULL,
                        [Responsavel] nvarchar(100) NULL,
                        [CreatedAt] datetime2 NOT NULL,
                        [UpdatedAt] datetime2 NULL,
                        [IsDeleted] bit NOT NULL,
                        CONSTRAINT [PK_Projetos] PRIMARY KEY ([Id])
                    )
                END
            ");

            // Verifica se a tabela Tarefas já existe antes de criar
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Tarefas')
                BEGIN
                    CREATE TABLE [Tarefas] (
                        [Id] int NOT NULL IDENTITY(1,1),
                        [Titulo] nvarchar(200) NOT NULL,
                        [Descricao] nvarchar(1000) NULL,
                        [Status] nvarchar(50) NOT NULL,
                        [Responsavel] nvarchar(100) NOT NULL,
                        [DataCriacao] datetime2 NOT NULL,
                        [DataPrazo] datetime2 NULL,
                        [DataConclusao] datetime2 NULL,
                        [Prioridade] int NOT NULL,
                        [ProjetoId] int NOT NULL,
                        [CreatedAt] datetime2 NOT NULL,
                        [UpdatedAt] datetime2 NULL,
                        [IsDeleted] bit NOT NULL,
                        CONSTRAINT [PK_Tarefas] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_Tarefas_Projetos_ProjetoId] FOREIGN KEY ([ProjetoId]) REFERENCES [Projetos] ([Id]) ON DELETE CASCADE
                    )
                END
            ");

            // Cria índices apenas se não existirem
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Projetos_IsDeleted' AND object_id = OBJECT_ID('Projetos'))
                BEGIN
                    CREATE INDEX [IX_Projetos_IsDeleted] ON [Projetos] ([IsDeleted]) WHERE [IsDeleted] = 0
                END
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Projetos_Status' AND object_id = OBJECT_ID('Projetos'))
                BEGIN
                    CREATE INDEX [IX_Projetos_Status] ON [Projetos] ([Status])
                END
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Tarefas_DataPrazo' AND object_id = OBJECT_ID('Tarefas'))
                BEGIN
                    CREATE INDEX [IX_Tarefas_DataPrazo] ON [Tarefas] ([DataPrazo])
                END
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Tarefas_IsDeleted' AND object_id = OBJECT_ID('Tarefas'))
                BEGIN
                    CREATE INDEX [IX_Tarefas_IsDeleted] ON [Tarefas] ([IsDeleted]) WHERE [IsDeleted] = 0
                END
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Tarefas_ProjetoId' AND object_id = OBJECT_ID('Tarefas'))
                BEGIN
                    CREATE INDEX [IX_Tarefas_ProjetoId] ON [Tarefas] ([ProjetoId])
                END
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Tarefas_Responsavel' AND object_id = OBJECT_ID('Tarefas'))
                BEGIN
                    CREATE INDEX [IX_Tarefas_Responsavel] ON [Tarefas] ([Responsavel])
                END
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Tarefas_Status' AND object_id = OBJECT_ID('Tarefas'))
                BEGIN
                    CREATE INDEX [IX_Tarefas_Status] ON [Tarefas] ([Status])
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tarefas");

            migrationBuilder.DropTable(
                name: "Projetos");
        }
    }
}
