
CREATE PROC [dbo].[Envio_Estado_Ins_sp] 
    @IdEstado int,
    @Nombre varchar(50)
AS 
	INSERT INTO [dbo].[Envio_Estado] ([Nombre])
	SELECT @Nombre
