CREATE PROCEDURE [dbo].[AreaAcademica_ByDescripcion_Sel_sp]
        @Descripcion VARCHAR(50)
AS 
        SELECT  *
        FROM    AreaAcademica
        WHERE   ( @Descripcion = ''
                  OR ( DescripcionCorta LIKE '%' + @Descripcion + '%' )
                  OR ( DescripcionInterna LIKE '%' + @Descripcion + '%' )
                  OR ( DescripcionExterna LIKE '%' + @Descripcion + '%' )
                )
        ORDER BY DescripcionInterna
