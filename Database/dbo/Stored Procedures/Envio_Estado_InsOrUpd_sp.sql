
CREATE PROC [dbo].[Envio_Estado_InsOrUpd_sp] 
    @IdEstado int,
    @Nombre varchar(50)
AS 
declare @IDENTITY INT

IF @IdEstado = -1
BEGIN
	INSERT INTO [dbo].[Envio_Estado] ([Nombre])
	SELECT @Nombre
	SET @IDENTITY = @@IDENTITY
END
ELSE
BEGIN
	UPDATE [dbo].[Envio_Estado]
	SET    [Nombre] = @Nombre
	WHERE  [IdEstado] = @IdEstado
	SET @IDENTITY = @IdEstado 
END 

SELECT @IDENTITY 
