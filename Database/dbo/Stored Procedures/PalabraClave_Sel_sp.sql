CREATE PROCEDURE [dbo].[PalabraClave_Sel_sp]
AS 
        SELECT  Id ,
                Descripcion ,
                ts
        FROM    PalabraClave
        order by descripcion
