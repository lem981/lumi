
CREATE PROCEDURE dbo.DRM_Manual_Documentos_Get_sp
@id INT 
AS
SELECT * FROM DRM_Manual_Documentos
WHERE id = @id
