if not exists(select * from sys.columns where Name = N'Horario' and Object_ID = Object_ID(N'Envio_Actividad'))
begin
   alter table Envio_Actividad add Horario varchar(20)  NULL
end

if not exists(select * from sys.columns where Name = N'Titulo' and Object_ID = Object_ID(N'Envio_Actividad'))
begin
   alter table Envio_Actividad add Titulo varchar(255)  NULL
end

EXEC BorrarProcedure  'Envio_Actividad_Get_sp'
GO
CREATE PROC [dbo].[Envio_Actividad_Get_sp] 
    @IdActividad INT,
    @IdBloque INT,
    @IdEnvio INT
AS 
	SELECT [IdActividad], [IdBloque], [IdEnvio], IdSiplac, Horario, Titulo 
	FROM   [dbo].[Envio_Actividad] 
	WHERE  ([IdActividad] = @IdActividad OR @IdActividad IS NULL) 
	       AND ([IdBloque] = @IdBloque OR @IdBloque IS NULL) 
	       AND ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
	ORDER BY IdActividad
GO

EXEC BorrarProcedure  'Envio_Actividad_Ins_sp'
GO
CREATE PROC [dbo].[Envio_Actividad_Ins_sp] 
    @IdActividad int,
    @IdBloque int,
    @IdEnvio int,
	@IdSiplac int,
    @Horario varchar(20),
    @Titulo varchar(255)
AS 
	INSERT INTO [dbo].[Envio_Actividad] ([IdBloque], [IdEnvio], IdSiplac, Horario, Titulo)
	SELECT @IdBloque, @IdEnvio, @IdSiplac, @Horario, @Titulo 
	
	SELECT SCOPE_IDENTITY()	
GO

EXEC BorrarProcedure  'Envio_Actividad_Upd_sp'
GO
CREATE PROC [dbo].[Envio_Actividad_Upd_sp] 
    @IdActividad int,
    @IdBloque int,
    @IdEnvio int,
	@IdSiplac int,
    @Horario varchar(20),
    @Titulo varchar(255)
AS 
	UPDATE [dbo].[Envio_Actividad]
	SET    [IdBloque] = @IdBloque, [IdEnvio] = @IdEnvio, [IdSiplac] = @IdSiplac, [Horario] = @Horario, [Titulo] = @Titulo
	WHERE  [IdActividad] = @IdActividad
	       AND [IdBloque] = @IdBloque
	       AND [IdEnvio] = @IdEnvio	
GO

EXEC BorrarProcedure  'Envio_Actividad_Del_sp'
GO
CREATE PROC [dbo].[Envio_Actividad_Del_sp] 
    @IdActividad int
AS 
	DELETE
	FROM   [dbo].[Envio_Actividad]
	WHERE  [IdActividad] = @IdActividad
GO

