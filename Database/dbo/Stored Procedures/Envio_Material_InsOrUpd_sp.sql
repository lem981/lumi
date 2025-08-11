
CREATE PROC [dbo].[Envio_Material_InsOrUpd_sp] 
    @IdMaterial int,
    @IdActividad int,
    @IdBloque int,
    @IdEnvio int,
    @NombreAdjunto varchar(200),
    @ReferenciaAlDocumento varchar(500),
    @Enviado bit ,
	@EnCarpeta bit,
	@IdSiplac int,
	@AdjuntoOriginal varchar(200)
AS 
DECLARE @IDENTITY INT

IF @IdMaterial = -1
BEGIN
	INSERT INTO [dbo].[Envio_Material] ([IdActividad], [IdBloque], [IdEnvio], [NombreAdjunto], [ReferenciaAlDocumento], [Enviado],[EnCarpeta],[IdSiplac],[AdjuntoOriginal])
	SELECT @IdActividad, @IdBloque, @IdEnvio, @NombreAdjunto, @ReferenciaAlDocumento, @Enviado,@EnCarpeta,@IdSiplac,@AdjuntoOriginal
	SET @IDENTITY = @@IDENTITY
END
ELSE
BEGIN
	UPDATE [dbo].[Envio_Material]
	SET    [IdActividad] = @IdActividad, [IdBloque] = @IdBloque, [IdEnvio] = @IdEnvio, [NombreAdjunto] = @NombreAdjunto, [ReferenciaAlDocumento] = @ReferenciaAlDocumento, [Enviado]=@Enviado,[EnCarpeta]=@EnCarpeta,[IdSiplac]=@IdSiplac,[AdjuntoOriginal]=@AdjuntoOriginal
	WHERE  [IdMaterial] = @IdMaterial
	       AND [IdActividad] = @IdActividad
	       AND [IdBloque] = @IdBloque
	       AND [IdEnvio] = @IdEnvio
	SET @IDENTITY = @IdMaterial 
END 
SELECT @IDENTITY 


