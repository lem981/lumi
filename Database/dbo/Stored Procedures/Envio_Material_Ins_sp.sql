			  
CREATE PROC [dbo].[Envio_Material_Ins_sp] 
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
	INSERT INTO [dbo].[Envio_Material] ([IdActividad], [IdBloque], [IdEnvio], [NombreAdjunto], [ReferenciaAlDocumento],[Enviado], [EnCarpeta], [IdSiplac],[AdjuntoOriginal], LinkSingleClick, Comentario, Peso)
	SELECT @IdActividad, @IdBloque, @IdEnvio, @NombreAdjunto, @ReferenciaAlDocumento, @Enviado, @EnCarpeta,@IdSiplac,@AdjuntoOriginal, @LinkSingleClick, @Comentario, @Peso 

	SELECT SCOPE_IDENTITY()	
