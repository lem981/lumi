CREATE PROCEDURE [Pais_Sel_sp] 
AS 
        SELECT  Id , 
                Descripcion , 
                Id_Region , 
                ts 
        FROM    Pais 
        ORDER BY Descripcion