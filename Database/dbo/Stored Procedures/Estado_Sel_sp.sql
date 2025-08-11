CREATE PROCEDURE [dbo].[Estado_Sel_sp]
AS 
        SELECT  Id ,
                Descripcion ,
                ts
        FROM    Estado
