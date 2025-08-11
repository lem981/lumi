
CREATE PROC [dbo].[AD_Aprobador_Ins_sp] 
    @IdAprobador int,
    @Apellido varchar(200),
    @Nombre varchar(200),
    @Email varchar(200)
AS
	INSERT INTO [dbo].[AD_Aprobador] ([Apellido], [Nombre], [E-mail])
	SELECT @Apellido, @Nombre, @Email
