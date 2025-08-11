
CREATE PROC [dbo].[Envio_Actividad_InsOrUpd_sp] 
    @IdActividad int,
    @IdBloque int,
    @IdEnvio int
AS 
DECLARE @IDENTITY INT

IF @IdActividad = -1
BEGIN
	INSERT INTO [dbo].[Envio_Actividad] ([IdBloque], [IdEnvio])
	SELECT @IdBloque, @IdEnvio
	SET @IDENTITY = @@IDENTITY
END
ELSE
BEGIN
	UPDATE [dbo].[Envio_Actividad]
	SET    [IdBloque] = @IdBloque, [IdEnvio] = @IdEnvio
	WHERE  [IdActividad] = @IdActividad
	       AND [IdBloque] = @IdBloque
	       AND [IdEnvio] = @IdEnvio
	SET @IDENTITY = @IdActividad 	
END 
SELECT @IDENTITY

