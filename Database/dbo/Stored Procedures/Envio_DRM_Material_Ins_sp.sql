CREATE PROC [dbo].[Envio_DRM_Material_Ins_sp] 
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
	@Documento [varbinary](max),
	@Copias int,
	@IdPedidoDetalle int
	
AS 
	INSERT INTO [dbo].[Envio_DRM_Material] ( [IdEnvio], [NombreAdjunto], [ReferenciaAlDocumento],[Enviado], [EnCarpeta], [IdSiplac],[AdjuntoOriginal], LinkSingleClick, Comentario, Peso,Documento, Copias, IdPedidoDetalle)
	SELECT  @IdEnvio, @NombreAdjunto, @ReferenciaAlDocumento, @Enviado, @EnCarpeta,@IdSiplac,@AdjuntoOriginal, @LinkSingleClick, @Comentario, @Peso ,@Documento, @Copias, @IdPedidoDetalle

	SELECT SCOPE_IDENTITY()
	
