alter table dbo.Envio add [VersionCarpeta] int


EXEC BorrarProcedure 'Envio_Get_sp'
GO

CREATE PROC [dbo].[Envio_Get_sp] 
    @IdEnvio INT
AS 
	SELECT [IdEnvio], [FechaCreacion], [Materia], [Modulo], [Edicion], [Programa], [IdEstado], [FechaEstado] , LineaPrograma, TipoPrograma, IdPrograma, IdModulo, IdMateria, IdLineaPrograma, IdTipoPrograma, MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria,UsuarioModificacion, LinkFrontEnd ,[VersionCarpeta],(SELECT TOP 1 [IdEstadoViejo] FROM [dbo].[Envio_Estado_Log] WHERE ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) ORDER BY Fecha DESC) AS 'EstadoAnterior'  
	FROM   [dbo].[Envio] 
	WHERE  ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
GO

EXEC BorrarProcedure 'Envio_Ins_sp'
GO
CREATE PROC [dbo].[Envio_Ins_sp] 
    @IdEnvio int,
    @FechaCreacion datetime,
    @Materia varchar(200),
    @Modulo varchar(200),
    @Edicion varchar(200),
    @Programa varchar(200),
    @IdEstado int,
    @FechaEstado datetime,
	@LineaPrograma varchar(200),
	@TipoPrograma varchar(200),
	@IdPrograma int,
	@IdModulo int,
	@IdMateria int,
	@IdLineaPrograma int,
	@IdTipoPrograma int,
	@MotivoUltimoRechazo varchar(8000),
	@UsuarioCreacion varchar(200),
	@UsuarioSecretaria varchar(200),
	@LinkFrontEnd varchar(200),
	@VersionCarpeta int
AS 
	INSERT INTO [dbo].[Envio] ([FechaCreacion], [Materia], [Modulo], [Edicion], [Programa], [IdEstado], 
	[FechaEstado], [LineaPrograma], [TipoPrograma], [IdPrograma], [IdModulo], [IdMateria], [IdLineaPrograma], [IdTipoPrograma], MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria,LinkFrontEnd,[VersionCarpeta])
	SELECT @FechaCreacion, @Materia, @Modulo, @Edicion, @Programa, @IdEstado, @FechaEstado, @LineaPrograma , @TipoPrograma, @IdPrograma, @IdModulo, @IdMateria ,
	@IdLineaPrograma ,@IdTipoPrograma, @MotivoUltimoRechazo, @UsuarioCreacion, @UsuarioSecretaria, @LinkFrontEnd,@VersionCarpeta
	
	SELECT SCOPE_IDENTITY()

GO

EXEC BorrarProcedure 'Envio_Upd_sp'
GO
CREATE PROC [dbo].[Envio_Upd_sp] 
    @IdEnvio int,
    @FechaCreacion datetime,
    @Materia varchar(200),
    @Modulo varchar(200),
    @Edicion varchar(200),
    @Programa varchar(200),
    @IdEstado int,
    @FechaEstado datetime,
	@LineaPrograma varchar(200),
	@TipoPrograma varchar(200),
	@IdPrograma int,
	@IdModulo int,
	@IdMateria int,
	@IdLineaPrograma int,
	@IdTipoPrograma int,
	@MotivoUltimoRechazo varchar(8000),
	@UsuarioCreacion varchar(200),
	@UsuarioSecretaria varchar(200),
	@LinkFrontEnd varchar(200),
	@UsuarioModificacion varchar(200),
	@VersionCarpeta int
AS 
	UPDATE [dbo].[Envio]
	SET    [FechaCreacion] = @FechaCreacion, [Materia] = @Materia, [Modulo] = @Modulo, [Edicion] = @Edicion, [Programa] = @Programa, [IdEstado] = @IdEstado, [FechaEstado] = @FechaEstado,
		   [LineaPrograma] = @LineaPrograma, [TipoPrograma] = @TipoPrograma, [IdPrograma] = @IdPrograma, [IdModulo] = @IdModulo, [IdMateria] = @IdMateria, 
		   [IdLineaPrograma] = @IdLineaPrograma, [IdTipoPrograma] = @IdTipoPrograma, [MotivoUltimoRechazo] = @MotivoUltimoRechazo, [UsuarioCreacion] = @UsuarioCreacion, [UsuarioSecretaria] = @UsuarioSecretaria, [LinkFrontEnd]=@LinkFrontEnd, 
		   [UsuarioModificacion]=@UsuarioModificacion, [VersionCarpeta]=@VersionCarpeta
	WHERE  [IdEnvio] = @IdEnvio
GO

EXEC BorrarProcedure 'Envio_Del_sp'
GO
CREATE PROC [dbo].[Envio_Del_sp] 
    @IdEnvio int
AS 
	DELETE
	FROM   [dbo].[Envio]
	WHERE  [IdEnvio] = @IdEnvio
GO

EXEC BorrarProcedure 'Envio_Get_Envios_sp'
GO
CREATE PROC [dbo].[Envio_Get_Envios_sp] 
    @IdLineaPrograma int,
	@IdPrograma int,
	@Edicion varchar(200),
	@IdModulo int,
	@IdMateria int,
	@IdEnvio int,
	@IdEstado int,
	@IdEstado2 int,
	@UsuarioSecretaria varchar(200),
    @FechaDesde datetime
AS 
	SELECT [IdEnvio], [FechaCreacion], [Materia], [Modulo], [Edicion], [Programa], [IdEstado], [FechaEstado], LineaPrograma, TipoPrograma, IdPrograma, IdModulo, IdMateria, IdLineaPrograma, IdTipoPrograma, MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria, LinkFrontEnd, UsuarioModificacion,-1 as 'EstadoAnterior',[VersionCarpeta]
	FROM   [dbo].[Envio] 
	WHERE  ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
	AND ([IdLineaPrograma] = @IdLineaPrograma OR @IdLineaPrograma IS NULL)
	AND ([IdPrograma] = @IdPrograma OR @IdPrograma IS NULL)
	AND ([Edicion] = @Edicion OR @Edicion IS NULL)
	AND ([IdModulo] = @IdModulo OR @IdModulo IS NULL)
	AND ([IdMateria] = @IdMateria OR @IdMateria IS NULL)
	AND (([IdEstado] = @IdEstado OR [IdEstado] = @IdEstado2) OR @IdEstado IS NULL)
	AND ([UsuarioSecretaria] = @UsuarioSecretaria OR @UsuarioSecretaria IS NULL)
	AND ([FechaCreacion] > @FechaDesde OR @FechaDesde IS NULL)

GO

EXEC BorrarProcedure 'Envio_Get_Id_sp'
GO
CREATE PROC [dbo].Envio_Get_Id_sp 
    @IdLineaPrograma int,
	@IdPrograma int,
	@Edicion varchar(200),
	@IdModulo int,
	@IdMateria int,
	@IdEstado int,
	@IdEstado2 int,
	@UsuarioSecretaria varchar(200),
    @FechaDesde datetime
AS 
	SELECT [IdEnvio], [FechaCreacion], [Materia], [Modulo], [Edicion], [Programa], [IdEstado], [FechaEstado] , LineaPrograma, TipoPrograma, IdPrograma, IdModulo, IdMateria, IdLineaPrograma, IdTipoPrograma, MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria, LinkFrontEnd,UsuarioModificacion, -1 as 'EstadoAnterior',[VersionCarpeta]
	FROM   [dbo].[Envio] 
	WHERE  ([IdLineaPrograma] = @IdLineaPrograma OR @IdLineaPrograma IS NULL)
	AND ([IdPrograma] = @IdPrograma OR @IdPrograma IS NULL)
	AND ([Edicion] = @Edicion OR @Edicion IS NULL)
	AND ([IdModulo] = @IdModulo OR @IdModulo IS NULL)
	AND ([IdMateria] = @IdMateria OR @IdMateria IS NULL)
	AND (([IdEstado] = @IdEstado OR [IdEstado] = @IdEstado2) OR @IdEstado IS NULL)
	AND ([UsuarioSecretaria] = @UsuarioSecretaria OR @UsuarioSecretaria IS NULL)
	AND ([FechaCreacion] > @FechaDesde OR @FechaDesde IS NULL)
GO

EXEC BorrarProcedure 'Envio_Upd_Rechazo_sp'
GO
CREATE  PROC [dbo].[Envio_Upd_Rechazo_sp] 
    @IdEnvio int,
	@MotivoUltimoRechazo varchar(8000)
AS 
-- IdEstado 3: "rechazado"
	UPDATE [dbo].[Envio]
	SET     [IdEstado] = 3, [MotivoUltimoRechazo] = @MotivoUltimoRechazo
	WHERE  [IdEnvio] = @IdEnvio
GO

EXEC BorrarProcedure 'Envio_Upd_CambioEstado_sp'
GO
CREATE  PROC [dbo].[Envio_Upd_CambioEstado_sp] 
    @IdEnvio int,
	@IdEstado int,
	@UsuarioSecretaria varchar(200)
AS 
	UPDATE [dbo].[Envio]
	SET     [IdEstado] = @IdEstado,
			[UsuarioSecretaria] = @UsuarioSecretaria
	WHERE  [IdEnvio] = @IdEnvio  
GO

EXEC BorrarProcedure 'Envio_Upd_ActualizarVersion_sp'
GO
CREATE  PROC [dbo].[Envio_Upd_ActualizarVersion_sp] 
    @IdEnvio int,
	@VersionCarpeta int
	
AS 
	UPDATE [dbo].[Envio]
	SET     [VersionCarpeta]=@VersionCarpeta
	WHERE  [IdEnvio] = @IdEnvio  

----------------------------------------------------------------------------------------
----------------------------------------------------------------------------------------

