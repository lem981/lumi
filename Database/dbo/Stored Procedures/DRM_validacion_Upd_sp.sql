
CREATE PROCEDURE dbo.DRM_validacion_Upd_sp
@idDRM UNIQUEIDENTIFIER,
@fechaUltimoAcceso DATETIME,
@ipUltimoAcceso VARCHAR(50),
@estado VARCHAR(50),
@cantidadCopiasRealizadas int,
@cantidadAperturasRealizadas int
AS
UPDATE DRM_validacion
SET FechaUltimoAccesso = @FechaUltimoAcceso,	
	IpUltimoAcceso = @ipUltimoAcceso,
	Estado = @Estado,
	CantidadCopiasRealizadas = @CantidadCopiasRealizadas,
	CantidadAperturasRealizadas = @CantidadAperturasRealizadas
WHERE IDDRM = @idDRM
