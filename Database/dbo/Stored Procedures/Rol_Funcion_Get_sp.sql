CREATE PROCEDURE [dbo].[Rol_Funcion_Get_sp] @iRol_Funcion_ID INT
AS 
        SELECT  Rol_Funcion_ID ,
                Rol_ID ,
                Funcion_ID ,
                TS
        FROM    Rol_Funcion
        WHERE   Rol_Funcion_ID = @iRol_Funcion_ID
