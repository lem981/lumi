

CREATE PROC [dbo].[Envio_DRM_Material_Adjunto_Ins_sp] 
    @IdMaterial int,
    @IdEnvio int,
    @NombreAdjunto varchar(200),
    @ReferenciaAlDocumento varchar(500),
	@Enviado bit,
	@EnCarpeta bit,
	@IdSiplac int,
	@AdjuntoOriginal varchar(200),
	@LinkSingleClick varchar(500),
	@Comentario varchar(200),
	@Peso bigint,
	@Documento [varbinary](max)
	
AS 
	INSERT INTO [dbo].[Envio_DRM_Material_Adjunto] ( [IdEnvio], [NombreAdjunto], [ReferenciaAlDocumento],[Enviado], [EnCarpeta], [IdSiplac],[AdjuntoOriginal], LinkSingleClick, Comentario, Peso, Documento)
	SELECT  @IdEnvio, @NombreAdjunto, @ReferenciaAlDocumento, @Enviado, @EnCarpeta,@IdSiplac,@AdjuntoOriginal, @LinkSingleClick, @Comentario, @Peso , @Documento

	SELECT SCOPE_IDENTITY()
	
