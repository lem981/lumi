CREATE PROCEDURE [dbo].[TipoMaterial_Grid_Sel_sp] ( @Texto VARCHAR(200) )
AS 
        SELECT  *
        FROM    TipoMaterial
        WHERE   @Texto IS NULL
                OR ( Descripcion LIKE '%' + @Texto + '%'
                     OR DescripcionCorta LIKE '%' + @Texto + '%'
                     OR DescripcionIngles LIKE '%' + @Texto + '%'
                   )
