CREATE PROCEDURE [dbo].[Rol_Funcion_Sel_sp]
AS 
        SELECT  Rol_Funcion_ID ,
                Rol_ID ,
                Funcion_ID ,
                TS
        FROM    Rol_Funcion
