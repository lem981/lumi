
CREATE PROC [dbo].[Envio_Material_Adjunto_Get_sp] 
    @IdMaterial INT,
    @IdActividad INT,
    @IdBloque INT,
    @IdEnvio INT
AS 
	SELECT [IdMaterial], [IdActividad], [IdBloque], [IdEnvio], [NombreAdjunto], [ReferenciaAlDocumento], Enviado, IdSiplac, LinkSingleClick, tm.Descripcion 'TiPoMaterial', o.Descripcion 'origen', ma.DocumentoNombre 'AdjuntoOriginal'
	FROM   [dbo].[Envio_Material_Adjunto] em left join MaterialAcademico ma on em.IdSiplac  = ma.Id
										left join TiPoMaterial tm on tm.Id = ma.Id_tipoMaterial
										left join origen o on o.id = ma.Id_origen 
	WHERE  ([IdMaterial] = @IdMaterial OR @IdMaterial IS NULL) 
	       AND ([IdActividad] = @IdActividad OR @IdActividad IS NULL) 
	       AND ([IdBloque] = @IdBloque OR @IdBloque IS NULL) 
	       AND ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
GO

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
GO


CREATE PROC [dbo].[Envio_Material_Adjunto_Upd_sp] 
    @IdMaterial int,
    @IdActividad int,
    @IdBloque int,
    @IdEnvio int,
    @NombreAdjunto varchar(200),
    @ReferenciaAlDocumento varchar(200),
	@Enviado bit,
	@LinkSingleClick varchar(500),
	@IdSiplac int,
	@AdjuntoOriginal varchar(200)
AS 
	UPDATE [dbo].[Envio_Material_Adjunto]
	SET    [IdActividad] = @IdActividad, [IdBloque] = @IdBloque, [IdEnvio] = @IdEnvio, [NombreAdjunto] = @NombreAdjunto, 
	[ReferenciaAlDocumento] = @ReferenciaAlDocumento, [Enviado] = @Enviado, [LinkSingleClick] = @LinkSingleClick, [IdSiplac] = @IdSiplac, [AdjuntoOriginal]=@AdjuntoOriginal
	WHERE  [IdMaterial] = @IdMaterial
	       AND [IdActividad] = @IdActividad
	       AND [IdBloque] = @IdBloque
	       AND [IdEnvio] = @IdEnvio
GO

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
GO

----------------------------------------------------------------------------------------
----------------------------------------------------------------------------------------

