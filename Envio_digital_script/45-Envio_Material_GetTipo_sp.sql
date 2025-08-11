CREATE PROCEDURE Envio_Material_GetTipo_sp
	@IdMaterial INT
AS
BEGIN
	SELECT TM.Id 'TipoMaterialId'
	FROM [dbo].[MaterialAcademico] MA 
	INNER JOIN TiPoMaterial TM 
	ON TM.Id = MA.Id_tipoMaterial
	WHERE MA.Id = @IdMaterial
END
GO
