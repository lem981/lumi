
CREATE PROC [dbo].[Envio_DRM_Estado_Ins_sp] 
    @IdEstado int,
    @Nombre varchar(50)
AS 
	INSERT INTO [dbo].[Envio_DRM_Estado] ([Nombre])
	SELECT @Nombre
	
	
