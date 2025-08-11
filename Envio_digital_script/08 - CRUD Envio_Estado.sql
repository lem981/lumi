
CREATE PROC [dbo].[Envio_Estado_Get_sp] 
    @IdEstado INT
AS 
	SELECT [IdEstado], [Nombre] 
	FROM   [dbo].[Envio_Estado] 
	WHERE  ([IdEstado] = @IdEstado OR @IdEstado IS NULL) 
GO

CREATE PROC [dbo].[Envio_Estado_Ins_sp] 
    @IdEstado int,
    @Nombre varchar(50)
AS 
	INSERT INTO [dbo].[Envio_Estado] ([Nombre])
	SELECT @Nombre
GO

CREATE PROC [dbo].[Envio_Estado_Upd_sp] 
    @IdEstado int,
    @Nombre varchar(50)
AS
	UPDATE [dbo].[Envio_Estado]
	SET    [Nombre] = @Nombre
	WHERE  [IdEstado] = @IdEstado
GO

CREATE PROC [dbo].[Envio_Estado_Del_sp] 
    @IdEstado int
AS 
	DELETE
	FROM   [dbo].[Envio_Estado]
	WHERE  [IdEstado] = @IdEstado
GO


CREATE PROC [dbo].Estado_Get_Estados_sp 
    @IdLineaPrograma int,
	@IdPrograma int,
	@Edicion varchar(200),
	@IdModulo int,
	@IdMateria int,
    @FechaDesde datetime
AS 
	SELECT DISTINCT Envio_Estado.IdEstado, Envio_Estado.Nombre
	FROM   Envio_Estado  inner join Envio on Envio_Estado.IdEstado = Envio.IdEstado 
	WHERE  ([IdLineaPrograma] = @IdLineaPrograma OR @IdLineaPrograma IS NULL)
	AND ([IdPrograma] = @IdPrograma OR @IdPrograma IS NULL)
	AND ([Edicion] = @Edicion OR @Edicion IS NULL)
	AND ([IdModulo] = @IdModulo OR @IdModulo IS NULL)
	AND ([IdMateria] = @IdMateria OR @IdMateria IS NULL)
	AND ([FechaCreacion] > @FechaDesde OR @FechaDesde IS NULL)
GO

