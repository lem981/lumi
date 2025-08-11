
CREATE PROC [dbo].[LUMINI_Material_Academico_Ins_sp] 
    @IdMaterial int
AS 
	INSERT INTO [dbo].[LUMINI_Material_Academico] ([IdMaterial])
	SELECT @IdMaterial
