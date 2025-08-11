
CREATE PROC [dbo].[AD_Aprobador_Upd_sp] 
    @IdAprobador int,
    @Apellido varchar(200),
    @Nombre varchar(200),
    @Email varchar(200)
AS 
	UPDATE [dbo].[AD_Aprobador]
	SET    [Apellido] = @Apellido, [Nombre] = @Nombre, [E-mail] = @Email
	WHERE  [IdAprobador] = @IdAprobador
