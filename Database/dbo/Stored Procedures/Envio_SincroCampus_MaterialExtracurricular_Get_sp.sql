
CREATE PROC [dbo].[Envio_SincroCampus_MaterialExtracurricular_Get_sp] 
   @IdPrograma INT,
    @IdModulo INT
AS
 
	SELECT m.IdEnvio, m.Nombre, m.ReferenciaAlDocumento, e.IdPrograma, e.IdModulo
			FROM   [dbo].[Envio_Material_Extracurricular] m 	
			left join Envio e ON e.IdEnvio = m.IdEnvio											
	WHERE  (e.IdModulo = @IdModulo OR @IdModulo IS NULL) 
	       AND (e.IdPrograma = @IdPrograma OR @IdPrograma IS NULL) 
	       AND m.Nombre != ''
	       AND m.ReferenciaAlDocumento != ''

