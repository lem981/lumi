CrEATE PROCEDURE [dbo].[PalabraClave_ByDescripcion_Sel_sp]
        @Descripcion VARCHAR(50)
AS 
        SELECT  *
        FROM    PalabraClave
        WHERE   ( @Descripcion = ''
                  OR ( Descripcion LIKE '%' + @Descripcion + '%' )
                )
        ORDER BY Descripcion
