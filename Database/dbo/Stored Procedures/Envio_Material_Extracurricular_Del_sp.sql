
CREATE PROC [dbo].[Envio_Material_Extracurricular_Del_sp] 
    @IdEnvio int
AS 
      DELETE
      FROM   [dbo].[Envio_Material_Extracurricular]
      WHERE  [IdEnvio] = @IdEnvio      
