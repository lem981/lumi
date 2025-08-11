
CREATE PROC [dbo].[Envio_DRM_Get_Estado_sp] 
    @IdEnvio INT,
    @FechaDesde datetime
AS 
	SELECT [IdEnvio], [FechaCreacion], [Materia], [Modulo], [Edicion], [Programa], [IdEstado], [FechaEstado] , LineaPrograma, TipoPrograma, IdPrograma, IdModulo, IdMateria, IdLineaPrograma, IdTipoPrograma, MotivoUltimoRechazo, UsuarioCreacion, CampusVirtual
	FROM   [dbo].[EnvioDRM] 
	WHERE  ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
	AND FechaCreacion > @FechaDesde
