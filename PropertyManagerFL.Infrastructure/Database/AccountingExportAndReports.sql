/* ============================================================
   Exportação contabilística + histórico de avaliações
   Idempotent migration for existing Dev/test databases.
   New installs already include these objects in
   SqlData_Script/PropertyManagerDB.sql.

   Tables:
     dbo.ContabilidadeExportPerfis
     dbo.ContabilidadeExportMapeamentos
     dbo.ContabilidadeExportLotes
     dbo.FracoesAvaliacoes

   No existing table or row is modified or deleted.
   ============================================================ */

SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'dbo.ContabilidadeExportPerfis', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ContabilidadeExportPerfis]
    (
        [Id] int IDENTITY(1,1) NOT NULL,
        [Nome] nvarchar(100) NOT NULL,
        [Formato] varchar(10) NOT NULL CONSTRAINT [DF_ContabilidadeExportPerfis_Formato] DEFAULT ('CSV'),
        [Separador] nvarchar(4) NOT NULL CONSTRAINT [DF_ContabilidadeExportPerfis_Separador] DEFAULT (N';'),
        [DecimalSeparador] nvarchar(4) NOT NULL CONSTRAINT [DF_ContabilidadeExportPerfis_Decimal] DEFAULT (N','),
        [Codificacao] varchar(30) NOT NULL CONSTRAINT [DF_ContabilidadeExportPerfis_Codificacao] DEFAULT ('utf-8'),
        [FormatoData] varchar(20) NOT NULL CONSTRAINT [DF_ContabilidadeExportPerfis_FormatoData] DEFAULT ('dd/MM/yyyy'),
        [CriadoEm] datetime2(7) NOT NULL CONSTRAINT [DF_ContabilidadeExportPerfis_CriadoEm] DEFAULT (SYSDATETIME()),
        [AtualizadoEm] datetime2(7) NULL,
        CONSTRAINT [PK_ContabilidadeExportPerfis] PRIMARY KEY CLUSTERED ([Id])
    );
    CREATE UNIQUE INDEX [UX_ContabilidadeExportPerfis_Nome]
        ON [dbo].[ContabilidadeExportPerfis] ([Nome]);
END;
GO

IF OBJECT_ID(N'dbo.ContabilidadeExportMapeamentos', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ContabilidadeExportMapeamentos]
    (
        [Id] int IDENTITY(1,1) NOT NULL,
        [PerfilId] int NOT NULL,
        [OrigemTipo] varchar(30) NOT NULL,
        [OrigemId] int NOT NULL CONSTRAINT [DF_ContabilidadeExportMapeamentos_OrigemId] DEFAULT (0),
        [ContaDestino] nvarchar(60) NOT NULL,
        [DescricaoDestino] nvarchar(200) NULL,
        CONSTRAINT [PK_ContabilidadeExportMapeamentos] PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT [FK_ContabilidadeExportMapeamentos_Perfis] FOREIGN KEY ([PerfilId])
            REFERENCES [dbo].[ContabilidadeExportPerfis] ([Id]) ON DELETE CASCADE
    );
    CREATE UNIQUE INDEX [UX_ContabilidadeExportMapeamentos_Origem]
        ON [dbo].[ContabilidadeExportMapeamentos] ([PerfilId], [OrigemTipo], [OrigemId]);
END;
GO

IF OBJECT_ID(N'dbo.ContabilidadeExportLotes', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ContabilidadeExportLotes]
    (
        [Id] int IDENTITY(1,1) NOT NULL,
        [PerfilId] int NULL,
        [PerfilNome] nvarchar(100) NOT NULL,
        [DataInicio] date NOT NULL,
        [DataFim] date NOT NULL,
        [IncluirRendas] bit NOT NULL,
        [IncluirDespesas] bit NOT NULL,
        [Formato] varchar(10) NOT NULL,
        [FicheiroNome] nvarchar(260) NOT NULL,
        [NumeroLinhas] int NOT NULL,
        [TotalRendimentos] decimal(14,2) NOT NULL,
        [TotalDespesas] decimal(14,2) NOT NULL,
        [TotalGeral] decimal(14,2) NOT NULL,
        [Utilizador] nvarchar(256) NULL,
        [DataExportacao] datetime2(7) NOT NULL CONSTRAINT [DF_ContabilidadeExportLotes_DataExportacao] DEFAULT (SYSDATETIME()),
        CONSTRAINT [PK_ContabilidadeExportLotes] PRIMARY KEY CLUSTERED ([Id])
    );
    CREATE INDEX [IX_ContabilidadeExportLotes_Data]
        ON [dbo].[ContabilidadeExportLotes] ([DataExportacao] DESC, [Id] DESC);
END;
GO

IF OBJECT_ID(N'dbo.FracoesAvaliacoes', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[FracoesAvaliacoes]
    (
        [Id] int IDENTITY(1,1) NOT NULL,
        [ID_Fracao] int NOT NULL,
        [DataAvaliacao] date NOT NULL,
        [Valor] decimal(14,2) NOT NULL,
        [Avaliador] nvarchar(150) NULL,
        [Notas] nvarchar(1000) NULL,
        [RegistadoEm] datetime2(7) NOT NULL CONSTRAINT [DF_FracoesAvaliacoes_RegistadoEm] DEFAULT (SYSDATETIME()),
        CONSTRAINT [PK_FracoesAvaliacoes] PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT [FK_FracoesAvaliacoes_Fracoes] FOREIGN KEY ([ID_Fracao])
            REFERENCES [dbo].[Fracoes] ([Id])
    );
    CREATE INDEX [IX_FracoesAvaliacoes_Fracao_Data]
        ON [dbo].[FracoesAvaliacoes] ([ID_Fracao], [DataAvaliacao] DESC, [Id] DESC);
END;
GO

/* Default profile so a fresh database can export immediately. Mappings are left empty on
   purpose: the user must choose the destination accounts before exporting. */
IF NOT EXISTS (SELECT 1 FROM [dbo].[ContabilidadeExportPerfis])
BEGIN
    INSERT INTO [dbo].[ContabilidadeExportPerfis]
        ([Nome], [Formato], [Separador], [DecimalSeparador], [Codificacao], [FormatoData])
    VALUES
        (N'Padrão', 'CSV', N';', N',', 'utf-8', 'dd/MM/yyyy');
END;
GO
