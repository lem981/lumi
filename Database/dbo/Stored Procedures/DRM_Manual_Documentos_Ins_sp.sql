
CREATE PROCEDURE dbo.DRM_Manual_Documentos_Ins_sp
@documento VARBINARY(MAX), @descripcion VARCHAR(MAX)
AS
INSERT INTO DRM_Manual_Documentos
(Documento, FechaCreacion,Descripcion)VALUES (@documento,GETDATE(),@descripcion)
SELECT @@IDENTITY
