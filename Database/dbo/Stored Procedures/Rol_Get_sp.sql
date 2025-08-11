CREATE PROCEDURE [dbo].[Rol_Get_sp] @iRol_ID INT
AS 
        SELECT  Rol_ID ,
                Rol_Nombre ,
                TS
        FROM    Rol
        WHERE   Rol_ID = @iRol_ID
