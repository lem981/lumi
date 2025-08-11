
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
