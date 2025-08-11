
CREATE PROC [dbo].[Envio_Bloque_InsOrUpd_sp] 
    @IdBloque int,
    @IdEnvio int,
    @Terminado bit,
    @Titulo varchar(255),
    @Materia varchar(255),
    @Area varchar(255),
    @Turno int,
    @Fecha datetime
AS 
DECLARE @IDENTITY INT

IF @IdBloque = -1
BEGIN
	INSERT INTO [dbo].[Envio_Bloque] ([IdEnvio], [Terminado], [Titulo], [Materia], [Area], [Turno], [Fecha])
	SELECT @IdEnvio, @Terminado, @Titulo, @Materia, @Area, @Turno, @Fecha
	SET @IDENTITY = @@IDENTITY
END
ELSE
BEGIN
	UPDATE [dbo].[Envio_Bloque]
	SET    [IdEnvio] = @IdEnvio, [Terminado] = @Terminado, [Titulo] = @Titulo, [Materia] = @Materia, [Area] = @Area, [Turno] = @Turno, [Fecha] = @Fecha
	WHERE  [IdBloque] = @IdBloque
	       AND [IdEnvio] = @IdEnvio
	SET @IDENTITY = @IdBloque 
END 
SELECT @IDENTITY
