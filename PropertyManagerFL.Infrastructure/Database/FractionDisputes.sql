/* ============================================================================
   Fraction disputes / litigation (independent process, no data deletion)
   Idempotent migration for existing databases.
   ============================================================================ */

SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID('dbo.Disputas', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Disputas]
    (
        [Id] int IDENTITY(1,1) NOT NULL,
        [ID_Fracao] int NOT NULL,
        [ID_Arrendamento] int NULL,
        [Motivo] nvarchar(200) NOT NULL,
        [Notas] nvarchar(2000) NULL,
        [DataInicio] date NOT NULL,
        [DataResolucao] date NULL,
        [Estado] tinyint NOT NULL CONSTRAINT DF_Disputas_Estado DEFAULT (1), /* 1=Aberto 2=Resolvido */
        [Resultado] tinyint NULL, /* 1=MantemAlugada 2=FicouLivre */
        [DataCriacao] datetime2(7) NOT NULL CONSTRAINT DF_Disputas_DataCriacao DEFAULT (SYSDATETIME()),
        [DataAtualizacao] datetime2(7) NULL,
        CONSTRAINT PK_Disputas PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT FK_Disputas_Fracoes FOREIGN KEY ([ID_Fracao]) REFERENCES [dbo].[Fracoes]([Id]),
        CONSTRAINT FK_Disputas_Arrendamentos FOREIGN KEY ([ID_Arrendamento]) REFERENCES [dbo].[Arrendamentos]([Id]),
        CONSTRAINT CK_Disputas_Estado CHECK ([Estado] IN (1,2)),
        CONSTRAINT CK_Disputas_Resultado CHECK ([Resultado] IS NULL OR [Resultado] IN (1,2))
    );
    CREATE INDEX [IX_Disputas_Fracao] ON [dbo].[Disputas]([ID_Fracao]);
    CREATE INDEX [IX_Disputas_Arrendamento] ON [dbo].[Disputas]([ID_Arrendamento]);
    CREATE INDEX [IX_Disputas_Estado] ON [dbo].[Disputas]([Estado]);
    CREATE UNIQUE INDEX [UX_Disputas_Fracao_Ativa] ON [dbo].[Disputas]([ID_Fracao]) WHERE [Estado] = 1;
END;
GO

IF OBJECT_ID('dbo.DisputaPassos', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DisputaPassos]
    (
        [Id] int IDENTITY(1,1) NOT NULL,
        [ID_Disputa] int NOT NULL,
        [Data] date NOT NULL,
        [Descricao] nvarchar(1000) NOT NULL,
        [DataCriacao] datetime2(7) NOT NULL CONSTRAINT DF_DisputaPassos_DataCriacao DEFAULT (SYSDATETIME()),
        CONSTRAINT PK_DisputaPassos PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT FK_DisputaPassos_Disputas FOREIGN KEY ([ID_Disputa]) REFERENCES [dbo].[Disputas]([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_DisputaPassos_Disputa] ON [dbo].[DisputaPassos]([ID_Disputa], [Data], [Id]);
END;
GO

/* ---------- Read / listing ---------- */

CREATE OR ALTER PROCEDURE [dbo].[usp_Disputas_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT D.Id, D.ID_Fracao AS Id_Fracao, D.ID_Arrendamento AS Id_Arrendamento,
           D.Motivo, D.Notas, D.DataInicio, D.DataResolucao, D.Estado, D.Resultado,
           F.Descricao AS FracaoDescricao, I.Descricao AS ImovelDescricao, F.Id_Imovel AS Id_Imovel,
           A.ID_Inquilino AS Id_Inquilino, INQ.Nome AS NomeInquilino,
           CASE WHEN D.Estado = 1 THEN 1 ELSE 0 END AS EmLitigio
    FROM dbo.Disputas D
        INNER JOIN dbo.Fracoes F ON F.Id = D.ID_Fracao
        INNER JOIN dbo.Imoveis I ON I.Id = F.Id_Imovel
        LEFT JOIN dbo.Arrendamentos A ON A.Id = D.ID_Arrendamento
        LEFT JOIN dbo.Inquilinos INQ ON INQ.Id = A.ID_Inquilino
    ORDER BY D.Estado ASC, D.DataInicio DESC, D.Id DESC;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Disputas_GetById]
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT D.Id, D.ID_Fracao AS Id_Fracao, D.ID_Arrendamento AS Id_Arrendamento,
           D.Motivo, D.Notas, D.DataInicio, D.DataResolucao, D.Estado, D.Resultado,
           F.Descricao AS FracaoDescricao, I.Descricao AS ImovelDescricao, F.Id_Imovel AS Id_Imovel,
           A.ID_Inquilino AS Id_Inquilino, INQ.Nome AS NomeInquilino,
           CASE WHEN D.Estado = 1 THEN 1 ELSE 0 END AS EmLitigio
    FROM dbo.Disputas D
        INNER JOIN dbo.Fracoes F ON F.Id = D.ID_Fracao
        INNER JOIN dbo.Imoveis I ON I.Id = F.Id_Imovel
        LEFT JOIN dbo.Arrendamentos A ON A.Id = D.ID_Arrendamento
        LEFT JOIN dbo.Inquilinos INQ ON INQ.Id = A.ID_Inquilino
    WHERE D.Id = @Id;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Disputas_GetByFracao]
    @IdFracao int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT D.Id, D.ID_Fracao AS Id_Fracao, D.ID_Arrendamento AS Id_Arrendamento,
           D.Motivo, D.Notas, D.DataInicio, D.DataResolucao, D.Estado, D.Resultado,
           F.Descricao AS FracaoDescricao, I.Descricao AS ImovelDescricao, F.Id_Imovel AS Id_Imovel,
           A.ID_Inquilino AS Id_Inquilino, INQ.Nome AS NomeInquilino,
           CASE WHEN D.Estado = 1 THEN 1 ELSE 0 END AS EmLitigio
    FROM dbo.Disputas D
        INNER JOIN dbo.Fracoes F ON F.Id = D.ID_Fracao
        INNER JOIN dbo.Imoveis I ON I.Id = F.Id_Imovel
        LEFT JOIN dbo.Arrendamentos A ON A.Id = D.ID_Arrendamento
        LEFT JOIN dbo.Inquilinos INQ ON INQ.Id = A.ID_Inquilino
    WHERE D.ID_Fracao = @IdFracao
    ORDER BY D.Estado ASC, D.DataInicio DESC, D.Id DESC;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Disputas_GetAtivaByFracao]
    @IdFracao int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 1 D.Id, D.ID_Fracao AS Id_Fracao, D.ID_Arrendamento AS Id_Arrendamento,
           D.Motivo, D.Notas, D.DataInicio, D.DataResolucao, D.Estado, D.Resultado,
           F.Descricao AS FracaoDescricao, I.Descricao AS ImovelDescricao, F.Id_Imovel AS Id_Imovel,
           A.ID_Inquilino AS Id_Inquilino, INQ.Nome AS NomeInquilino,
           1 AS EmLitigio
    FROM dbo.Disputas D
        INNER JOIN dbo.Fracoes F ON F.Id = D.ID_Fracao
        INNER JOIN dbo.Imoveis I ON I.Id = F.Id_Imovel
        LEFT JOIN dbo.Arrendamentos A ON A.Id = D.ID_Arrendamento
        LEFT JOIN dbo.Inquilinos INQ ON INQ.Id = A.ID_Inquilino
    WHERE D.ID_Fracao = @IdFracao AND D.Estado = 1
    ORDER BY D.DataInicio DESC, D.Id DESC;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Disputas_GetAtivaByArrendamento]
    @IdArrendamento int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 1 D.Id, D.ID_Fracao AS Id_Fracao, D.ID_Arrendamento AS Id_Arrendamento,
           D.Motivo, D.Notas, D.DataInicio, D.DataResolucao, D.Estado, D.Resultado,
           F.Descricao AS FracaoDescricao, I.Descricao AS ImovelDescricao, F.Id_Imovel AS Id_Imovel,
           A.ID_Inquilino AS Id_Inquilino, INQ.Nome AS NomeInquilino,
           1 AS EmLitigio
    FROM dbo.Disputas D
        INNER JOIN dbo.Fracoes F ON F.Id = D.ID_Fracao
        INNER JOIN dbo.Imoveis I ON I.Id = F.Id_Imovel
        LEFT JOIN dbo.Arrendamentos A ON A.Id = D.ID_Arrendamento
        LEFT JOIN dbo.Inquilinos INQ ON INQ.Id = A.ID_Inquilino
    WHERE D.ID_Arrendamento = @IdArrendamento AND D.Estado = 1
    ORDER BY D.DataInicio DESC, D.Id DESC;
END;
GO

/* ---------- Write ---------- */

CREATE OR ALTER PROCEDURE [dbo].[usp_Disputas_Insert]
    @Id_Fracao int,
    @Id_Arrendamento int = NULL,
    @Motivo nvarchar(200),
    @Notas nvarchar(2000) = NULL,
    @DataInicio date
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Hoje date = CAST(GETDATE() AS date);
    DECLARE @ArrendamentoInicio date;

    /* Dados obrigatórios e limites das colunas (Notas é opcional). */
    IF @Motivo IS NULL OR LTRIM(RTRIM(@Motivo)) = '' OR LEN(@Motivo) > 200
       OR (@Notas IS NOT NULL AND LEN(@Notas) > 2000)
       OR @DataInicio > @Hoje
       OR @Id_Arrendamento IS NULL
    BEGIN
        SELECT CAST(0 AS int) AS NewId;
        RETURN;
    END;

    SELECT @ArrendamentoInicio = A.Data_Inicio FROM dbo.Arrendamentos A WHERE A.Id = @Id_Arrendamento;
    IF @ArrendamentoInicio IS NULL OR @DataInicio < @ArrendamentoInicio
    BEGIN
        SELECT CAST(0 AS int) AS NewId;
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM dbo.Disputas WHERE ID_Fracao = @Id_Fracao AND Estado = 1)
    BEGIN
        RAISERROR(N'JÃ¡ existe um litÃ­gio aberto para esta fraÃ§Ã£o.', 16, 1);
        RETURN;
    END;

    INSERT INTO dbo.Disputas (ID_Fracao, ID_Arrendamento, Motivo, Notas, DataInicio, Estado)
    VALUES (@Id_Fracao, @Id_Arrendamento, @Motivo, @Notas, @DataInicio, 1);

    SELECT CAST(SCOPE_IDENTITY() AS int) AS NewId;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Disputas_Update]
    @Id int,
    @Motivo nvarchar(200),
    @Notas nvarchar(2000) = NULL,
    @DataInicio date
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Hoje date = CAST(GETDATE() AS date);

    /* A data de início não pode ser futura, nem anterior ao arrendamento,
       nem posterior ao passo mais antigo já registado. */
    UPDATE D
    SET D.Motivo = @Motivo,
        D.Notas = @Notas,
        D.DataInicio = @DataInicio,
        D.DataAtualizacao = SYSDATETIME()
    FROM dbo.Disputas D
    WHERE D.Id = @Id
      AND D.Estado = 1
      AND @Motivo IS NOT NULL AND LTRIM(RTRIM(@Motivo)) <> '' AND LEN(@Motivo) <= 200
      AND (@Notas IS NULL OR LEN(@Notas) <= 2000)
      AND @DataInicio <= @Hoje
      AND NOT EXISTS (SELECT 1 FROM dbo.DisputaPassos P WHERE P.ID_Disputa = D.Id AND P.Data < @DataInicio)
      AND (@DataInicio >= ISNULL((SELECT A.Data_Inicio FROM dbo.Arrendamentos A WHERE A.Id = D.ID_Arrendamento), @DataInicio));
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Disputas_Resolve]
    @Id int,
    @DataResolucao date,
    @Resultado tinyint
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Hoje date = CAST(GETDATE() AS date);

    IF NOT EXISTS (SELECT 1 FROM dbo.Disputas WHERE Id = @Id AND Estado = 1)
    BEGIN
        RAISERROR(N'LitÃ­gio nÃ£o encontrado ou jÃ¡ resolvido.', 16, 1);
        RETURN;
    END;

    /* Resolução coerente com o início do processo e com o último passo registado. */
    UPDATE D
    SET D.Estado = 2,
        D.Resultado = @Resultado,
        D.DataResolucao = @DataResolucao,
        D.DataAtualizacao = SYSDATETIME()
    FROM dbo.Disputas D
    WHERE D.Id = @Id
      AND D.Estado = 1
      AND @DataResolucao >= D.DataInicio
      AND @DataResolucao <= @Hoje
      AND @DataResolucao >= ISNULL((SELECT MAX(P.Data) FROM dbo.DisputaPassos P WHERE P.ID_Disputa = D.Id), D.DataInicio);
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_DisputaPassos_GetByDisputa]
    @IdDisputa int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT P.Id, P.ID_Disputa AS Id_Disputa, P.Data, P.Descricao
    FROM dbo.DisputaPassos P
    WHERE P.ID_Disputa = @IdDisputa
    ORDER BY P.Data DESC, P.Id DESC;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_DisputaPassos_Insert]
    @Id_Disputa int,
    @Data date,
    @Descricao nvarchar(1000)
AS
BEGIN
    SET NOCOUNT ON;

    /* Historial só cresce enquanto o litígio estiver aberto e nunca antes do início. */
    IF NOT EXISTS (SELECT 1 FROM dbo.Disputas
                   WHERE Id = @Id_Disputa AND Estado = 1 AND @Data >= DataInicio)
        RETURN;
    IF @Descricao IS NULL OR LTRIM(RTRIM(@Descricao)) = '' OR LEN(@Descricao) > 1000
        RETURN;

    INSERT INTO dbo.DisputaPassos (ID_Disputa, Data, Descricao)
    VALUES (@Id_Disputa, @Data, @Descricao);
    SELECT CAST(SCOPE_IDENTITY() AS int) AS NewId;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_DisputaPassos_Update]
    @Id int,
    @Data date,
    @Descricao nvarchar(1000)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE P
    SET P.Data = @Data,
        P.Descricao = @Descricao
    FROM dbo.DisputaPassos P
        INNER JOIN dbo.Disputas D ON D.Id = P.ID_Disputa
    WHERE P.Id = @Id
      AND D.Estado = 1
      AND @Data >= D.DataInicio
      AND @Descricao IS NOT NULL AND LTRIM(RTRIM(@Descricao)) <> '' AND LEN(@Descricao) <= 1000;

    SELECT @@ROWCOUNT AS Affected;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_DisputaPassos_Delete]
    @Id int
AS
BEGIN
    SET NOCOUNT ON;

    DELETE P
    FROM dbo.DisputaPassos P
        INNER JOIN dbo.Disputas D ON D.Id = P.ID_Disputa
    WHERE P.Id = @Id AND D.Estado = 1;

    SELECT @@ROWCOUNT AS Affected;
END;
GO

/* Expose active dispute on fraction readers (EmLitigio). */
CREATE OR ALTER PROCEDURE [dbo].[usp_Fracoes_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT F.Id, F.Ativa, F.Descricao, F.ValorRenda, F.AreaBrutaPrivativa, F.AreaBrutaDependente,
           F.CasasBanho, F.Varanda, F.Terraco, F.Garagem, F.Arrecadacao, F.LugarEstacionamento,
           F.Fotos, F.Notas, F.Tipologia, F.Matriz, F.Andar, F.Lado, F.AnoUltAvaliacao,
           F.ValorUltAvaliacao, F.LicencaHabitacao, F.DataEmissaoLicencaHabitacao,
           F.ID_CertificadoEnergetico, CE.Descricao CertificadoEnergetico,
           F.ID_TipoPropriedade, F.Id_Imovel, F.Situacao, F.Conservacao, F.GasCanalizado,
           F.CozinhaEquipada, EC.Descricao EstadoConservacao, SF.Descricao SituacaoFracao,
           TF.Descricao TipologiaFracao, I.Descricao DescricaoImovel,
           TP.Descricao TipoPropriedade,
           CASE WHEN AL.Id IS NULL THEN 0 ELSE 1 END IsAlienada,
           AL.DataAlienacao, AL.TipoAlienacao, AL.Valor AlienacaoValor,
           AL.Comprador AlienacaoComprador, AL.Notas AlienacaoNotas,
           CASE WHEN EXISTS (SELECT 1 FROM Arrendamentos A WHERE A.ID_Fracao = F.Id)
                  OR EXISTS (SELECT 1 FROM Contratos C WHERE C.ID_Fracao = F.Id)
                  OR EXISTS (SELECT 1 FROM Recebimentos R WHERE R.ID_Propriedade = F.Id)
                THEN 1 ELSE 0 END HasHistory,
           CASE WHEN EXISTS (SELECT 1 FROM dbo.Disputas D WHERE D.ID_Fracao = F.Id AND D.Estado = 1) THEN 1 ELSE 0 END EmLitigio
    FROM Fracoes F
        INNER JOIN Imoveis I ON F.Id_Imovel = I.Id
        INNER JOIN TipologiaFracao TF ON F.Tipologia = TF.Id
        INNER JOIN SituacaoFracao SF ON F.Situacao = SF.Id
        INNER JOIN EstadoConservacao EC ON F.Conservacao = EC.Id
        INNER JOIN TipoPropriedade TP ON F.ID_TipoPropriedade = TP.Id
        INNER JOIN TipoCertificadoEnergetico CE ON F.ID_CertificadoEnergetico = CE.Id
        LEFT JOIN Alienacoes AL ON AL.ID_Fracao = F.Id;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Fracoes_GetPropertyUnits] (@id int)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT F.Id, F.Ativa, F.Descricao, F.ValorRenda, F.AreaBrutaPrivativa, F.AreaBrutaDependente,
           F.CasasBanho, F.Varanda, F.Terraco, F.Garagem, F.Arrecadacao, F.LugarEstacionamento,
           F.Fotos, F.Notas, F.Tipologia, F.Matriz, F.Andar, F.Lado, F.AnoUltAvaliacao,
           F.ValorUltAvaliacao, F.ID_TipoPropriedade, F.Id_Imovel, F.Situacao, F.Conservacao,
           F.GasCanalizado, F.CozinhaEquipada, EC.Descricao EstadoConservacao,
           SF.Descricao SituacaoFracao, TF.Descricao TipologiaFracao,
           I.Descricao DescricaoImovel, TP.Descricao TipoPropriedade,
           CASE WHEN AL.Id IS NULL THEN 0 ELSE 1 END IsAlienada,
           AL.DataAlienacao, AL.TipoAlienacao, AL.Valor AlienacaoValor,
           AL.Comprador AlienacaoComprador, AL.Notas AlienacaoNotas,
           CASE WHEN EXISTS (SELECT 1 FROM Arrendamentos A WHERE A.ID_Fracao = F.Id)
                  OR EXISTS (SELECT 1 FROM Contratos C WHERE C.ID_Fracao = F.Id)
                  OR EXISTS (SELECT 1 FROM Recebimentos R WHERE R.ID_Propriedade = F.Id)
                THEN 1 ELSE 0 END HasHistory,
           CASE WHEN EXISTS (SELECT 1 FROM dbo.Disputas D WHERE D.ID_Fracao = F.Id AND D.Estado = 1) THEN 1 ELSE 0 END EmLitigio
    FROM Fracoes F
        INNER JOIN Imoveis I ON F.Id_Imovel = I.Id
        INNER JOIN TipologiaFracao TF ON F.Tipologia = TF.Id
        INNER JOIN SituacaoFracao SF ON F.Situacao = SF.Id
        INNER JOIN EstadoConservacao EC ON F.Conservacao = EC.Id
        INNER JOIN TipoPropriedade TP ON F.ID_TipoPropriedade = TP.Id
        LEFT JOIN Alienacoes AL ON AL.ID_Fracao = F.Id
    WHERE F.Id_Imovel = @id;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Fracoes_GetById] (@Id int)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT F.Id, F.Ativa, F.Descricao, F.ValorRenda, F.AreaBrutaPrivativa, F.AreaBrutaDependente,
           F.CasasBanho, F.Varanda, F.Terraco, F.Garagem, F.Arrecadacao, F.LugarEstacionamento,
           F.Fotos, F.Notas, F.Tipologia, F.Matriz, F.Andar, F.Lado, F.AnoUltAvaliacao,
           F.ValorUltAvaliacao, F.LicencaHabitacao, F.DataEmissaoLicencaHabitacao,
           F.ID_CertificadoEnergetico, CE.Descricao CertificadoEnergetico,
           F.ID_TipoPropriedade, F.Id_Imovel, F.Situacao, F.Conservacao, F.GasCanalizado,
           F.CozinhaEquipada, EC.Descricao EstadoConservacao, SF.Descricao SituacaoFracao,
           TF.Descricao TipologiaFracao, I.Descricao DescricaoImovel,
           TP.Descricao TipoPropriedade,
           CASE WHEN AL.Id IS NULL THEN 0 ELSE 1 END IsAlienada,
           AL.DataAlienacao, AL.TipoAlienacao, AL.Valor AlienacaoValor,
           AL.Comprador AlienacaoComprador, AL.Notas AlienacaoNotas,
           CASE WHEN EXISTS (SELECT 1 FROM Arrendamentos A WHERE A.ID_Fracao = F.Id)
                  OR EXISTS (SELECT 1 FROM Contratos C WHERE C.ID_Fracao = F.Id)
                  OR EXISTS (SELECT 1 FROM Recebimentos R WHERE R.ID_Propriedade = F.Id)
                THEN 1 ELSE 0 END HasHistory,
           CASE WHEN EXISTS (SELECT 1 FROM dbo.Disputas D WHERE D.ID_Fracao = F.Id AND D.Estado = 1) THEN 1 ELSE 0 END EmLitigio
    FROM Fracoes F
        INNER JOIN Imoveis I ON F.Id_Imovel = I.Id
        INNER JOIN TipologiaFracao TF ON F.Tipologia = TF.Id
        INNER JOIN SituacaoFracao SF ON F.Situacao = SF.Id
        INNER JOIN EstadoConservacao EC ON F.Conservacao = EC.Id
        INNER JOIN TipoPropriedade TP ON F.ID_TipoPropriedade = TP.Id
        INNER JOIN TipoCertificadoEnergetico CE ON F.ID_CertificadoEnergetico = CE.Id
        LEFT JOIN Alienacoes AL ON AL.ID_Fracao = F.Id
    WHERE F.Id = @Id;
END;
GO
