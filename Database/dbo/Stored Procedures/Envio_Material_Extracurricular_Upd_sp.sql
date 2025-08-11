
CREATE PROC [dbo].[Envio_Material_Extracurricular_Upd_sp] 
    @IdEnvio int,
    @ReferenciaAlDocumento varchar(200),
    @Nombre varchar(100)
AS 
	UPDATE [dbo].[Envio_Material_Extracurricular]
	SET    [ReferenciaAlDocumento] = @ReferenciaAlDocumento, [Nombre] = @Nombre
	WHERE  [IdEnvio] = @IdEnvio
