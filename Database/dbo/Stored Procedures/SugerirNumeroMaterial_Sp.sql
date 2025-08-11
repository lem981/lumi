CREATE PROCEDURE [dbo].[SugerirNumeroMaterial_Sp]
AS 
        SELECT  ISNULL(MAX(NumeroMaterial), 0) + 1
        FROM    materialAcademico
