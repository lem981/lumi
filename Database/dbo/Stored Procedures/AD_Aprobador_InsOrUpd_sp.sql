
CREATE PROC [dbo].[AD_Aprobador_InsOrUpd_sp] 
    @IdAprobador int,
    @Apellido varchar(200),
    @Nombre varchar(200),
    @Email varchar(200)
AS 
DECLARE @IDENTITY INT

IF  @IdAprobador = -1
BEGIN
	INSERT INTO [dbo].[AD_Aprobador] ([Apellido], [Nombre], [E-mail])
	SELECT @Apellido, @Nombre, @Email
	SET @IDENTITY = @@IDENTITY
END
ELSE
BEGIN
	UPDATE [dbo].[AD_Aprobador]
	SET    [Apellido] = @Apellido, [Nombre] = @Nombre, [E-mail] = @Email
	WHERE  [IdAprobador] = @IdAprobador
	SET @IDENTITY = @IdAprobador 
END 

SELECT @IDENTITY 
