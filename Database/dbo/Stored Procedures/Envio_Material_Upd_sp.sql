CREATE PROC [dbo].[Envio_Material_Upd_sp] 
    @IdMaterial int,
    @IdActividad int,
    @IdBloque int,
    @IdEnvio int,
    @NombreAdjunto varchar(200),
    @ReferenciaAlDocumento varchar(500),
	@Enviado bit,
	@EnCarpeta bit,
	@IdSiplac int,
	@AdjuntoOriginal varchar(200),
	@LinkSingleClick varchar(500),
	@Comentario varchar(200),
	@Peso bigint

AS 
	UPDATE [dbo].[Envio_Material]
	SET    [IdActividad] = @IdActividad, [IdBloque] = @IdBloque, [IdEnvio] = @IdEnvio, [NombreAdjunto] = @NombreAdjunto, [ReferenciaAlDocumento] = @ReferenciaAlDocumento, 
		   [Enviado] = @Enviado, [EnCarpeta] = @EnCarpeta,[IdSiplac] = @IdSiplac,
		   [AdjuntoOriginal]=@AdjuntoOriginal,[LinkSingleClick]=@LinkSingleClick, [Comentario] = @Comentario, Peso = @Peso
	WHERE  [IdMaterial] = @IdMaterial
	       AND [IdActividad] = @IdActividad
	       AND [IdBloque] = @IdBloque
	       AND [IdEnvio] = @IdEnvio
		   
