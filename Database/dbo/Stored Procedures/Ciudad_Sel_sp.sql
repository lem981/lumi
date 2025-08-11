CREATE PROCEDURE [dbo].[Ciudad_Sel_sp]
AS 
        SELECT  Id ,
                Descripcion ,
                Id_Pais ,
                ts
        FROM    Ciudad
			ORDER BY Descripcion
