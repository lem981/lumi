CREATE PROCEDURE [dbo].[Rol_ByNombre_sp] @Nombre VARCHAR(100)
AS 
        SELECT  *
        FROM    Rol
        WHERE   ( @Nombre = ''
                  OR ( Rol_Nombre LIKE '%' + @Nombre + '%' )
                )
