CREATE PROCEDURE [dbo].[Funcion_GetByRol_sp] @RolID INT
AS 
        SELECT  CASE WHEN Funcion_Padre_id IS NULL THEN Funcion_Nombre
                     WHEN Funcion_esMenu = 1 THEN '...' + Funcion_Nombre
                     WHEN Funcion_esMenu = 0 THEN '......' + Funcion_Nombre
                     ELSE Funcion_Nombre
                END Funcion_Nombre ,
                CASE WHEN R.Rol_id IS NOT NULL THEN 1
                     ELSE 0
                END Asignado ,
                f.Funcion_Id FuncionId
        FROM    funcion F
                LEFT JOIN Rol_Funcion Rf
                ON F.Funcion_id = Rf.Funcion_Id
                   AND Rf.Rol_id = @RolId
                LEFT JOIN Rol R
                ON Rf.Rol_id = R.Rol_id
        ORDER BY F.Orden_Jerarquico
