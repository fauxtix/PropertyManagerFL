/*
    MarketFields.sql — campos de contrato neutros ao mercado (Fase 1).

    Idempotente: pode ser executado mais do que uma vez sem erro.
    Aplicar em Dev/teste antes de arrancar a app com o código novo.
    NÃO executar no servidor de Produção sem backup prévio.

    Alterações:
      - Proprietarios.IBAN (substitui o NIB hardcoded no contrato)
      - Fracoes.DataEmissaoCertificadoEnergetico (validade calculada no contrato)
      - ApplicationSettings.MesesCaucao (valor da caução = renda * meses)
      - ApplicationSettings.ValidadeCertificadoEnergeticoEmAnos (default 10)
*/

IF COL_LENGTH('dbo.Proprietarios', 'IBAN') IS NULL
BEGIN
    ALTER TABLE dbo.Proprietarios ADD IBAN nvarchar(34) NULL;
END
GO

IF COL_LENGTH('dbo.Fracoes', 'DataEmissaoCertificadoEnergetico') IS NULL
BEGIN
    ALTER TABLE dbo.Fracoes
        ADD DataEmissaoCertificadoEnergetico datetime NOT NULL
            CONSTRAINT DF_Fracoes_DataEmissaoCertificadoEnergetico DEFAULT ('19000101');
END
GO

IF COL_LENGTH('dbo.ApplicationSettings', 'MesesCaucao') IS NULL
BEGIN
    ALTER TABLE dbo.ApplicationSettings
        ADD MesesCaucao tinyint NOT NULL
            CONSTRAINT DF_ApplicationSettings_MesesCaucao DEFAULT (1);
END
GO

IF COL_LENGTH('dbo.ApplicationSettings', 'ValidadeCertificadoEnergeticoEmAnos') IS NULL
BEGIN
    ALTER TABLE dbo.ApplicationSettings
        ADD ValidadeCertificadoEnergeticoEmAnos tinyint NOT NULL
            CONSTRAINT DF_ApplicationSettings_ValidadeCertificadoEnergeticoEmAnos DEFAULT (10);
END
GO

IF COL_LENGTH('dbo.ApplicationSettings', 'MarketProfile') IS NULL
BEGIN
    ALTER TABLE dbo.ApplicationSettings
        ADD MarketProfile nvarchar(10) NOT NULL
            CONSTRAINT DF_ApplicationSettings_MarketProfile DEFAULT ('PT');
END
GO
