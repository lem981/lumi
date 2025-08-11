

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
