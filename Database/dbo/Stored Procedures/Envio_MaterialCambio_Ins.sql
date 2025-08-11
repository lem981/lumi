
CREATE PROC [dbo].[Envio_MaterialCambio_Ins] 
    @IdGestionDeCambio int,
    @IdSiplac int,
    @IdMaterial int,
    @IdActividad int,
    @IdBloque int,
    @IdEnvio int,
    @AdjuntoOriginal varchar(200),
    @LinkSingleClick varchar(500),
    @Titulo varchar(150),
    @Agregado bit,
    @Eliminado bit,
    @FechaCreacion datetime
AS 
	INSERT INTO [dbo].[Envio_MaterialCambio] ([IdGestionDeCambio], [IdSiplac], [IdMaterial], [IdActividad], [IdBloque], [IdEnvio], [AdjuntoOriginal], [LinkSingleClick], [Titulo], [Agregado], [Eliminado], [FechaCreacion])
	SELECT @IdGestionDeCambio, @IdSiplac, @IdMaterial, @IdActividad, @IdBloque, @IdEnvio, @AdjuntoOriginal, @LinkSingleClick, @Titulo, @Agregado, @Eliminado, @FechaCreacion
