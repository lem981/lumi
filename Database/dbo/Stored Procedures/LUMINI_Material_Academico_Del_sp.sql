
CREATE PROC [dbo].[LUMINI_Material_Academico_Del_sp] 
    @IdMaterial int
AS 
	DELETE
	FROM   [dbo].[LUMINI_Material_Academico]
	WHERE  [IdMaterial] = @IdMaterial
