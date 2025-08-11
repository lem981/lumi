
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
