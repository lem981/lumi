
CREATE PROC [dbo].[LUMINI_Material_Academico_Upd_sp] 
    @IdMaterial int
AS 
	UPDATE [dbo].[LUMINI_Material_Academico]
	SET    [IdMaterial] = @IdMaterial
	WHERE  [IdMaterial] = @IdMaterial 
