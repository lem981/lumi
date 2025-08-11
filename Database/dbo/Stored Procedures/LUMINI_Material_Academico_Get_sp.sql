
CREATE PROC [dbo].[LUMINI_Material_Academico_Get_sp] 
    @IdMaterial INT
AS 
	SELECT [IdMaterial] 
	FROM   [dbo].[LUMINI_Material_Academico] 
	WHERE  ([IdMaterial] = @IdMaterial OR @IdMaterial IS NULL) 
