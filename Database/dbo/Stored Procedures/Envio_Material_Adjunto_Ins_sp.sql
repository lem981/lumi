
CREATE PROC [dbo].[Envio_Material_Adjunto_Ins_sp] 
    @IdMaterial int,
    @IdActividad int,
    @IdBloque int,
    @IdEnvio int,
    @NombreAdjunto varchar(200),
    @ReferenciaAlDocumento varchar(500),
	@Enviado bit,
	@LinkSingleClick varchar(500),
	@IdSiplac int,
	@AdjuntoOriginal varchar(200)
AS
	INSERT INTO [dbo].[Envio_Material_Adjunto] ([IdActividad], [IdBloque], [IdEnvio], [NombreAdjunto], [ReferenciaAlDocumento], [Enviado], [LinkSingleClick],[IdSiplac],[AdjuntoOriginal])
	SELECT @IdActividad, @IdBloque, @IdEnvio, @NombreAdjunto, @ReferenciaAlDocumento, @Enviado, @LinkSingleClick, @IdSiplac, @AdjuntoOriginal
	
	SELECT SCOPE_IDENTITY()
