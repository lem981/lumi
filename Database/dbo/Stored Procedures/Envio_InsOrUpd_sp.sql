
CREATE PROC [dbo].[Envio_InsOrUpd_sp] 
    @IdEnvio int,
    @FechaCreacion datetime,
    @Materia char(10),
    @Modulo char(10),
    @Edicion char(10),
    @Programa char(10),
    @IdEstado int,
    @FechaEstado datetime
AS 
DECLARE @IDENTITY INT

IF @IdEnvio = -1
BEGIN
	INSERT INTO [dbo].[Envio] ([FechaCreacion], [Materia], [Modulo], [Edicion], [Programa], [IdEstado], [FechaEstado])
	SELECT @FechaCreacion, @Materia, @Modulo, @Edicion, @Programa, @IdEstado, @FechaEstado
	SET @IDENTITY = @@IDENTITY
END
ELSE
BEGIN
	UPDATE [dbo].[Envio]
	SET    [FechaCreacion] = @FechaCreacion, [Materia] = @Materia, [Modulo] = @Modulo, [Edicion] = @Edicion, [Programa] = @Programa, [IdEstado] = @IdEstado, [FechaEstado] = @FechaEstado
	WHERE  [IdEnvio] = @IdEnvio
	SET @IDENTITY = @IdEnvio 
END 
SELECT @IDENTITY 
