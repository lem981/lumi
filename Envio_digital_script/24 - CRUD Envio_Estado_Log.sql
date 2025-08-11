	
CREATE PROC [dbo].[Envio_Estado_Log_Get_sp] 
    @IdEstadoLog INT
AS 
	SELECT [IdEstadoLog], [IdEstadoNuevo], [IdEstadoViejo], [Usuario], [Fecha] 
	FROM   [dbo].[Envio_Estado_Log] 
	WHERE  ([IdEstadoLog] = @IdEstadoLog OR @IdEstadoLog IS NULL) 
GO

CREATE PROC [dbo].[Envio_Estado_Log_Ver] 
AS 
	SELECT 
	a.IdEnvio,
	(SELECT b2.Nombre FROM Envio_Estado b2 WHERE a.IdEstadoViejo = b2.IdEstado) 'Estado Anterior',
	(SELECT b1.Nombre FROM Envio_Estado b1 WHERE a.IdestadoNuevo = b1.IdEstado) 'Estado Nuevo',
	a.Usuario,
	a.Fecha 
	FROM Envio_Estado_log a
	ORDER BY fecha asc 
GO


CREATE PROC [dbo].[Envio_Estado_Log_Ins_sp] 
    @IdEnvio int,
	@IdEstadoNuevo int,
    @IdEstadoViejo int,
    @Usuario varchar(200),
    @Fecha datetime
AS 
	INSERT INTO [dbo].[Envio_Estado_Log] ([IdEnvio], [IdEstadoNuevo], [IdEstadoViejo], [Usuario], [Fecha])
	SELECT @IdEnvio, @IdEstadoNuevo, @IdEstadoViejo, @Usuario, @Fecha
GO
