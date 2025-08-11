CREATE PROCEDURE [dbo].[Rol_Funcion_Del_sp] @iRol_Funcion_ID INT
AS 
        DELETE  Rol_Funcion
        WHERE   Rol_Funcion_ID = @iRol_Funcion_ID
