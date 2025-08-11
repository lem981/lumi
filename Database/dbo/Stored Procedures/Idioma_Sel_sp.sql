CREATE PROCEDURE [dbo].[Idioma_Sel_sp]
AS 
        SELECT  Id ,
                DescripcionCorta ,
                Descripcion ,
                ts
        FROM    Idioma
