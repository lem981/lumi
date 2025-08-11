

CREATE PROCEDURE [dbo].[DRM_Manual_Documentos_upd_sp]
@id INT,
@documento VARBINARY(MAX), @descripcion VARCHAR(MAX)
AS
update DRM_Manual_Documentos SET Documento = @documento, Descripcion = @descripcion WHERE id = @id