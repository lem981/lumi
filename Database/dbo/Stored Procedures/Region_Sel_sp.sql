CREATE PROCEDURE [dbo].[Region_Sel_sp]
AS 
        SELECT  Id ,
                Descripcion ,
                ts
        FROM    Region
        ORDER BY Descripcion
