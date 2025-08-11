
CREATE PROC [dbo].[Envio_MaterialCambio_Ins_sp] 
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
    @AtributoModificado bit,
    @FechaCreacion datetime,
    @EnCarpeta bit
AS 
	INSERT INTO [dbo].[Envio_MaterialCambio] ([IdGestionDeCambio], [IdSiplac], [IdMaterial], [IdActividad], [IdBloque], [IdEnvio], [AdjuntoOriginal], [LinkSingleClick], [Titulo], [Agregado], [Eliminado],[AtributoModificado], [FechaCreacion], [EnCarpeta])
	SELECT @IdGestionDeCambio, @IdSiplac, @IdMaterial, @IdActividad, @IdBloque, @IdEnvio, @AdjuntoOriginal, @LinkSingleClick, @Titulo, @Agregado, @Eliminado,@AtributoModificado, @FechaCreacion,@EnCarpeta

