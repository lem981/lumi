
CREATE PROC [dbo].[Envio_Profesor_Ins_sp] 
    @IdEnvio int,
    @IdActividad int,
    @IdBloque int,
    @IdSiplac int,
    @Apellido varchar(100),
    @Nombre varchar(100),
    @Titulo varchar(200),
    @FechaAlta datetime,
    @Documento varchar(50),
    @TipoDocumento varchar(50),
    @ADNickName varchar(100),
    @Dedicacion varchar(100)
AS 
	INSERT INTO [dbo].[Envio_Profesor] ([IdEnvio], [IdActividad], [IdBloque], [IdSiplac], [Apellido], [Nombre], [Titulo], [FechaAlta], [Documento], [TipoDocumento], [ADNickName], [Dedicacion] )
	SELECT @IdEnvio, @IdActividad, @IdBloque, @IdSiplac, @Apellido, @Nombre, @Titulo,@FechaAlta, @Documento, @TipoDocumento, @ADNickName, @Dedicacion
	
	SELECT SCOPE_IDENTITY()

