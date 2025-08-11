CREATE PROC [dbo].[Envio_Material_Extracurricular_Get_sp] 
    @IdEnvio INT,
    @IdDocumento INT
AS 
	SELECT [IdEnvio], [ReferenciaAlDocumento], [Nombre] 
	FROM   [dbo].[Envio_Material_Extracurricular] 
	WHERE  ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 

