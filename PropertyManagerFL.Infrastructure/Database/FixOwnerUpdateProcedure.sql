/*
    FixOwnerUpdateProcedure.sql — corrige a procedure usp_Proprietarios_Update.

    Idempotente (CREATE OR ALTER): pode ser executado mais do que uma vez.
    Aplicar em Dev/teste antes de arrancar a app com o código novo.
    NÃO executar no servidor de Produção sem backup prévio e autorização.

    Alterações:
      - usp_Proprietarios_Update passa a filtrar WHERE [Id] = @Id.
        A definição anterior (snapshot SqlData_Script/PropertyManagerDB.sql) não
        tinha WHERE, pelo que gravar o Proprietário sobrescrevia todas as linhas
        da tabela Proprietarios.
*/

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Proprietarios_Update]
(
	@Id int,
	@Nome varchar(60),
	@Morada varchar(60),
	@CodPostal varchar(50),
	@Naturalidade varchar(50),
	@ID_EstadoCivil int,
	@DataNascimento datetime,
	@Identificacao varchar(75),
	@ValidadeCC datetime,
	@NIF varchar(9),
	@Contacto varchar(20),
	@eMail varchar(128),
	@Notas text
)
AS

SET NOCOUNT OFF;
UPDATE [Proprietarios] SET
	[Nome] = @Nome, [Morada] = @Morada, CodPostal = @CodPostal, [Naturalidade] = @Naturalidade, [ID_EstadoCivil] = @ID_EstadoCivil,
	[Contacto] = @Contacto, [eMail] = @eMail, [Notas] = @Notas, [NIF] = @NIF, [Identificacao] = @Identificacao,
	[ValidadeCC] = @ValidadeCC, [DataNascimento] = @DataNascimento
WHERE [Id] = @Id
GO
