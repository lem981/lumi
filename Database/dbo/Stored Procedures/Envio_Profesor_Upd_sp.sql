
CREATE PROC [dbo].[Envio_Profesor_Upd_sp] 
    @IdEnvio int,
    @IdActividad int,
    @IdBloque int,
    @IdProfesor int,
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

BEGIN
	UPDATE [dbo].[Envio_Profesor]
	SET    [IdEnvio] = @IdEnvio, [IdActividad] = @IdActividad, [IdBloque] = @IdBloque, [IdSiplac] = @IdSiplac, [Apellido] = @Apellido, [Nombre] = @Nombre, [Titulo] = @Titulo,[FechaAlta]=@FechaAlta, [Documento]=@Documento, [TipoDocumento]=@TipoDocumento, [ADNickName]= @ADNickName, [Dedicacion]= @Dedicacion
	WHERE  [IdEnvio] = @IdEnvio
	       AND [IdActividad] = @IdActividad
	       AND [IdBloque] = @IdBloque
	       AND [IdProfesor] = @IdProfesor
END 

