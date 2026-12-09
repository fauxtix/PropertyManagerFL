/*
    RentUpdateReferenceYear.sql — ano de referência do aumento de renda.

    Idempotente: pode ser executado mais do que uma vez sem erro.
    Aplicar em bases de dados Dev/test já existentes (e em Produção, com backup
    e autorização) antes de arrancar a app com o código novo.
    NÃO executar numa instalação fresca: o snapshot já inclui estas alterações.

    Alterações:
      - HistoricoAtualizacaoRendas.ReferenceYear (ano do coeficiente aplicado)
      - usp_Inquilinos_InsertRentUpdate passa a receber @ReferenceYear
      - usp_Inquilinos_CheckForPriorRentUpdates passa a filtrar pelo ano de referência
        (deixa de usar o ano da data de processamento)
      - usp_Inquilinos_GetAllRentUpdates / GetRentUpdates_ByTenantId devolvem ReferenceYear
*/

IF COL_LENGTH('dbo.HistoricoAtualizacaoRendas', 'ReferenceYear') IS NULL
BEGIN
    ALTER TABLE dbo.HistoricoAtualizacaoRendas ADD ReferenceYear int NULL;
END
GO

UPDATE dbo.HistoricoAtualizacaoRendas
SET ReferenceYear = YEAR(DateProcessed)
WHERE ReferenceYear IS NULL;
GO

IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.HistoricoAtualizacaoRendas')
      AND name = 'ReferenceYear'
      AND is_nullable = 1
)
BEGIN
    ALTER TABLE dbo.HistoricoAtualizacaoRendas ALTER COLUMN ReferenceYear int NOT NULL;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Inquilinos_InsertRentUpdate]
(
	@UnitId int,
	@PriorValue decimal(12, 2),
	@UpdatedValue decimal(12, 2),
	@ReferenceYear int
)
AS
BEGIN
	SET NOCOUNT OFF;
	INSERT INTO HistoricoAtualizacaoRendas(UnitId, DateProcessed, PriorValue, UpdatedValue, ReferenceYear)
	VALUES( @UnitId, GetDate(), @PriorValue, @UpdatedValue, @ReferenceYear)
END
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Inquilinos_CheckForPriorRentUpdates]
(
	@UnitId int,
	@Year int
)
AS
BEGIN
	SET NOCOUNT OFF;
	SELECT COUNT(1)
	FROM HistoricoAtualizacaoRendas
	WHERE UnitId = @UnitId AND
		ReferenceYear = @Year
END
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Inquilinos_GetAllRentUpdates]
AS
SET NOCOUNT ON;
SELECT	H.Id, H.UnitId, H.DateProcessed,
		H.PriorValue, H.UpdatedValue, H.ReferenceYear,
		F.Descricao DescricaoFracao, I.Nome NomeInquilino
FROM    HistoricoAtualizacaoRendas H
	INNER JOIN Arrendamentos A ON
		H.UnitId = A.ID_Fracao
	INNER JOIN Inquilinos I ON
		A.ID_Inquilino = I.Id
	INNER JOIN Fracoes F ON
		H.UnitId = F.Id
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Inquilinos_GetRentUpdates_ByTenantId] (@TenantId int)
AS
SET NOCOUNT ON;
SELECT	H.Id, H.UnitId, H.DateProcessed,
		H.PriorValue, H.UpdatedValue, H.ReferenceYear,
		F.Descricao DescricaoFracao, I.Nome NomeInquilino
FROM    HistoricoAtualizacaoRendas H
	INNER JOIN Arrendamentos A ON
		H.UnitId = A.ID_Fracao
	INNER JOIN Inquilinos I ON
		A.ID_Inquilino = I.Id
	INNER JOIN Fracoes F ON
		H.UnitId = F.Id
WHERE I.Id = @TenantId
GO
