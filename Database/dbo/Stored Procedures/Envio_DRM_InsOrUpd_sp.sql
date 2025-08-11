CREATE PROC [dbo].[Envio_DRM_InsOrUpd_sp] 
    @IdEnvio int,
    @FechaCreacion datetime,
  
    @IdEstado int,
    @FechaEstado datetime
AS 
DECLARE @IDENTITY INT

IF @IdEnvio = -1
BEGIN
	INSERT INTO [dbo].[Envio_DRM] ([FechaCreacion],  [IdEstado], [FechaEstado])
	SELECT @FechaCreacion,  @IdEstado, @FechaEstado
	SET @IDENTITY = @@IDENTITY
END
ELSE
BEGIN
	UPDATE [dbo].[Envio_DRM]
	SET    [FechaCreacion] = @FechaCreacion,  [IdEstado] = @IdEstado, [FechaEstado] = @FechaEstado
	WHERE  [IdEnvio] = @IdEnvio
	SET @IDENTITY = @IdEnvio 
END 
SELECT @IDENTITY 

