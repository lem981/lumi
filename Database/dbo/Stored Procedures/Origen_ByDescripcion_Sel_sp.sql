CREATE PROCEDURE [dbo].[Origen_ByDescripcion_Sel_sp]
        @Descripcion VARCHAR(50)
AS 
        SELECT  *
        FROM    Origen
        WHERE   ( @Descripcion = ''
                  OR ( Descripcion LIKE '%' + @Descripcion + '%' )
                  OR ( DescripcionCorta LIKE '%' + @Descripcion + '%' )
                )
        ORDER BY Descripcion
