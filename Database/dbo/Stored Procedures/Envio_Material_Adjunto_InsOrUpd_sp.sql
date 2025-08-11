
CREATE PROC [dbo].[Envio_Material_Adjunto_InsOrUpd_sp] 
    @IdMaterial int,
    @IdActividad int,
    @IdBloque int,
    @IdEnvio int,
    @NombreAdjunto varchar(200),
    @ReferenciaAlDocumento binary(10)
AS 
DECLARE @IDENTITY INT

IF @IdMaterial = -1
BEGIN
	INSERT INTO [dbo].[Envio_Material_Adjunto] ([IdActividad], [IdBloque], [IdEnvio], [NombreAdjunto], [ReferenciaAlDocumento])
	SELECT @IdActividad, @IdBloque, @IdEnvio, @NombreAdjunto, @ReferenciaAlDocumento
	SET @IDENTITY = @@IDENTITY
END
ELSE
BEGIN
	UPDATE [dbo].[Envio_Material_Adjunto]
	SET    [IdActividad] = @IdActividad, [IdBloque] = @IdBloque, [IdEnvio] = @IdEnvio, [NombreAdjunto] = @NombreAdjunto, [ReferenciaAlDocumento] = @ReferenciaAlDocumento
	WHERE  [IdMaterial] = @IdMaterial
	       AND [IdActividad] = @IdActividad
	       AND [IdBloque] = @IdBloque
	       AND [IdEnvio] = @IdEnvio
	SET @IDENTITY = @IdMaterial 
END 
SELECT @IDENTITY 

