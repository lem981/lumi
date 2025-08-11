CREATE PROC [dbo].[Estado_DRM_Get_Estados_sp] 
    @FechaDesde datetime
AS 
	SELECT DISTINCT Envio_DRM_Estado.IdEstado, Envio_DRM_Estado.Nombre
	FROM   Envio_DRM_Estado  inner join Envio_DRM on Envio_DRM_Estado.IdEstado = Envio_DRM.IdEstado 
	WHERE([FechaCreacion] > @FechaDesde OR @FechaDesde IS NULL)
