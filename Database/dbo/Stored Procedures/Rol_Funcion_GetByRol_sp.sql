CREATE PROCEDURE [dbo].[Rol_Funcion_GetByRol_sp] @RolID INT
AS 
        SELECT  *
        FROM    rol_Funcion
        WHERE   Rol_id = @RolId
