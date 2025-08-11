CREATE PROCEDURE [dbo].[Region_ByDescripcion_Sel_sp]
        @Descripcion VARCHAR(50)
AS 
        SELECT  *
        FROM    Region
        WHERE   ( @Descripcion = ''
                  OR ( Descripcion LIKE '%' + @Descripcion + '%' )
                )
        ORDER BY Descripcion
