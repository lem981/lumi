
CREATE PROC [dbo].[LUMINI_Material_Academico_Get_sp] 
    @IdMaterial INT
AS 
	SELECT [IdMaterial] 
	FROM   [dbo].[LUMINI_Material_Academico] 
	WHERE  ([IdMaterial] = @IdMaterial OR @IdMaterial IS NULL) 
GO

CREATE PROC [dbo].[LUMINI_Material_Academico_Ins_sp] 
    @IdMaterial int
AS 
	INSERT INTO [dbo].[LUMINI_Material_Academico] ([IdMaterial])
	SELECT @IdMaterial
GO

CREATE PROC [dbo].[LUMINI_Material_Academico_Upd_sp] 
    @IdMaterial int
AS 
	UPDATE [dbo].[LUMINI_Material_Academico]
	SET    [IdMaterial] = @IdMaterial
	WHERE  [IdMaterial] = @IdMaterial 
GO

CREATE PROC [dbo].[LUMINI_Material_Academico_Del_sp] 
    @IdMaterial int
AS 
	DELETE
	FROM   [dbo].[LUMINI_Material_Academico]
	WHERE  [IdMaterial] = @IdMaterial
GO

----------------------------------------------------------------------------------------
----------------------------------------------------------------------------------------

