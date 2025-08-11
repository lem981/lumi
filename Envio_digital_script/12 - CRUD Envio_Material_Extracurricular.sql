CREATE PROC [dbo].[Envio_Material_Extracurricular_Get_sp] 
    @IdEnvio INT,
    @IdDocumento INT
AS 
	SELECT [IdEnvio], [ReferenciaAlDocumento], [Nombre] 
	FROM   [dbo].[Envio_Material_Extracurricular] 
	WHERE  ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 

GO

CREATE PROC [dbo].[Envio_Material_Extracurricular_Ins_sp] 
    @IdEnvio int,
    @ReferenciaAlDocumento varchar(200),
    @Nombre varchar(100)
AS 
	INSERT INTO [dbo].[Envio_Material_Extracurricular] (IdEnvio, [ReferenciaAlDocumento], [Nombre])
	SELECT @IdEnvio, @ReferenciaAlDocumento, @Nombre
GO

CREATE PROC [dbo].[Envio_Material_Extracurricular_Upd_sp] 
    @IdEnvio int,
    @ReferenciaAlDocumento varchar(200),
    @Nombre varchar(100)
AS 
	UPDATE [dbo].[Envio_Material_Extracurricular]
	SET    [ReferenciaAlDocumento] = @ReferenciaAlDocumento, [Nombre] = @Nombre
	WHERE  [IdEnvio] = @IdEnvio
GO

CREATE PROC [dbo].[Envio_Material_Extracurricular_Del_sp] 
    @IdEnvio int
AS 
      DELETE
      FROM   [dbo].[Envio_Material_Extracurricular]
      WHERE  [IdEnvio] = @IdEnvio      
GO
