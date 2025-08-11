
CREATE PROC [dbo].[Envio_Material_Extracurricular_Ins_sp] 
    @IdEnvio int,
    @ReferenciaAlDocumento varchar(200),
    @Nombre varchar(100)
AS 
	INSERT INTO [dbo].[Envio_Material_Extracurricular] (IdEnvio, [ReferenciaAlDocumento], [Nombre])
	SELECT @IdEnvio, @ReferenciaAlDocumento, @Nombre
