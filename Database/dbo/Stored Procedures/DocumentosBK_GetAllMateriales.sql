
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
	
