CREATE PROC [dbo].[Envio_MaterialCambio_GetFromGestionDeCambio_sp] 
	@IdGestionDeCambio int
AS 
	SELECT [IdMaterialCambio], [IdGestionDeCambio], [IdEnvio],[IdSiplac],[IdMaterial],[IdBloque],[IdActividad],[AdjuntoOriginal],[LinkSingleClick],[Titulo],[Agregado],[Eliminado],[FechaCreacion],[AtributoModificado], [EnCarpeta]
	FROM   [dbo].[Envio_MaterialCambio] 
	WHERE  ([IdGestionDeCambio] = @IdGestionDeCambio ) 
	
