if not exists(select * from sys.columns where Name = N'Titulo' and Object_ID = Object_ID(N'Envio_Profesor'))
begin
   alter table Envio_Profesor add Titulo varchar(200)  NULL
end


EXEC BorrarProcedure  'Envio_Profesor_Get_sp'
GO
CREATE PROC [dbo].[Envio_Profesor_Get_sp] 
    @IdEnvio INT,
    @IdActividad INT,
    @IdBloque INT,
    @IdProfesor INT
AS 
	SELECT [IdEnvio], [IdActividad], [IdBloque], [IdProfesor], [IdSiplac], [Apellido], [Nombre], titulo
	FROM   [dbo].[Envio_Profesor] 
	WHERE  ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
	       AND ([IdActividad] = @IdActividad OR @IdActividad IS NULL) 
	       AND ([IdBloque] = @IdBloque OR @IdBloque IS NULL) 
	       AND ([IdProfesor] = @IdProfesor OR @IdProfesor IS NULL) 
GO

EXEC BorrarProcedure  'Envio_Profesor_Ins_sp'
GO
CREATE PROC [dbo].[Envio_Profesor_Ins_sp] 
    @IdEnvio int,
    @IdActividad int,
    @IdBloque int,
    @IdSiplac int,
    @Apellido varchar(100),
    @Nombre varchar(100),
    @Titulo varchar(200)
AS 
	INSERT INTO [dbo].[Envio_Profesor] ([IdEnvio], [IdActividad], [IdBloque], [IdSiplac], [Apellido], [Nombre], Titulo )
	SELECT @IdEnvio, @IdActividad, @IdBloque, @IdSiplac, @Apellido, @Nombre, @Titulo 
	
	SELECT SCOPE_IDENTITY()
GO

EXEC BorrarProcedure  'Envio_Profesor_Upd_sp'
GO
CREATE PROC [dbo].[Envio_Profesor_Upd_sp] 
    @IdEnvio int,
    @IdActividad int,
    @IdBloque int,
    @IdProfesor int,
    @IdSiplac int,
    @Apellido varchar(100),
    @Nombre varchar(100),
    @Titulo varchar(200)
AS 

BEGIN
	UPDATE [dbo].[Envio_Profesor]
	SET    [IdEnvio] = @IdEnvio, [IdActividad] = @IdActividad, [IdBloque] = @IdBloque, [IdSiplac] = @IdSiplac, [Apellido] = @Apellido, [Nombre] = @Nombre, [Titulo] = @Titulo
	WHERE  [IdEnvio] = @IdEnvio
	       AND [IdActividad] = @IdActividad
	       AND [IdBloque] = @IdBloque
	       AND [IdProfesor] = @IdProfesor
END 

GO

EXEC BorrarProcedure  'Envio_Profesor_Del_sp'
GO
CREATE PROC [dbo].[Envio_Profesor_Del_sp] 
    @IdProfesor int
AS 
	DELETE
	FROM   [dbo].[Envio_Profesor]
	WHERE [IdProfesor] = @IdProfesor
GO

EXEC BorrarProcedure  'Envio_Profesor_DelPorEnvio_sp'
GO
CREATE PROC [dbo].[Envio_Profesor_DelPorEnvio_sp] 
    @IdEnvio int
AS 
	DELETE
	FROM   [dbo].[Envio_Profesor]
	WHERE  [IdEnvio] = @IdEnvio

GO


