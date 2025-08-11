USE LUMINI_DB_TEST
GO
---------------------------------------------------------------------------------------
-- CREA LA TABLA DOCUMENTOBK PARA ALMACENAR LOS DOCUMENTOS ANTES DE SER MODIFICADOS
---------------------------------------------------------------------------------------
IF NOT EXISTS ( SELECT * FROM SYS.TABLES WHERE NAME ='DocumentosBK')
BEGIN
	CREATE TABLE dbo.DocumentosBK(
		id_MaterialAcademico	INT NOT NULL,
		fecha_BK				DATETIME NOT NULL,
		documentoWord			VARBINARY(MAX) NOT NULL,
		documentoPDF			VARBINARY(MAX) NULL
	)
END
GO

---------------------------------------------------------------------------------------
-- CREA EL SP PARA INSERTAR LOS DOCUMENTOS EN LA TABLA DE BK
---------------------------------------------------------------------------------------
IF EXISTS ( SELECT * FROM SYS.PROCEDURES WHERE  NAME = 'DocumentosBK_Ins_SP')
BEGIN
	DROP PROCEDURE dbo.DocumentosBK_Ins_SP
END
GO

CREATE PROCEDURE dbo.DocumentosBK_Ins_SP
@idMaterial INT
AS
BEGIN TRANSACTION
DECLARE @error BIT SET @error = 0
IF NOT EXISTS ( SELECT * FROM SYS.TABLES WHERE NAME = 'DocumentosBK' )
BEGIN
	SET @error = 1
	RAISERROR ('No se ha encontrado la table DocumentosBK.',10,1)
END

IF @error = 0 
BEGIN
	INSERT INTO DocumentosBK
	SELECT id, getdate(), documento, documentoPDF FROM MaterialAcademico
	where id = @idMaterial
END
IF (@@ERROR > 0 )
	ROLLBACK TRANSACTION
	
COMMIT TRANSACTION
GO


---------------------------------------------------------------------------------------
-- CREA EL SP PARA INSERTAR LOS DOCUMENTOS EN LA TABLA DE BK
---------------------------------------------------------------------------------------
IF EXISTS ( SELECT * FROM SYS.PROCEDURES WHERE NAME = 'DocumentosBK_GetAllMateriales' )
BEGIN
	DROP PROCEDURE dbo.DocumentosBK_GetAllMateriales
END
GO

CREATE PROCEDURE dbo.DocumentosBK_GetAllMateriales
@idStart int, @idEnd INT
AS
DECLARE @idOrigenIAE INT
set @idOrigenIAE = 77
	SELECT id FROM MaterialAcademico
	WHERE Documento IS NOT NULL 
	AND id between @idStart AND @idEnd 
	AND id_Origen = @idOrigenIAE
	AND (documentoExtension = 'application/msword'
	OR documentoExtension = 'application/vnd.openxmlformats-officedocument.wordprocessingml.document')
	AND RegeneraDoc = 1
	AND Activo = 1
	
GO

---------------------------------------------------------------------------------------
-- CREA LA TABLA DOCUMENTOBK_RANGO
---------------------------------------------------------------------------------------
IF NOT EXISTS ( SELECT * FROM SYS.TABLES WHERE NAME = 'DocumentosBK_Rango')
BEGIN
	CREATE TABLE dbo.DocumentosBK_Rango (
		id INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
		idDesde INT NOT NULL,
		idHasta INT NOT NULL )
END
GO

---------------------------------------------------------------------------------------
-- CREA EL SP PARA RECUPERAR EL RANGO
---------------------------------------------------------------------------------------
IF EXISTS ( SELECT * FROM SYS.PROCEDURES WHERE NAME = 'DocumentosRango_Get_sp' )
BEGIN
	DROP PROCEDURE dbo.DocumentosRango_Get_sp
END
GO

Create PROCEDURE [dbo].[DocumentosRango_Get_sp]
AS
SELECT top 1 * FROM DocumentosBK_Rango order by id DESC
GO

