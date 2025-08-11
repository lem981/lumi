
CREATE PROC [dbo].[Envio_Material_Adjunto_Del_sp] 
    @IdMaterial int,
    @IdActividad int,
    @IdBloque int,
    @IdEnvio int
AS 
	DELETE
	FROM   [dbo].[Envio_Material_Adjunto]
	WHERE  [IdMaterial] = @IdMaterial
	       AND [IdActividad] = @IdActividad
	       AND [IdBloque] = @IdBloque
	       AND [IdEnvio] = @IdEnvio
