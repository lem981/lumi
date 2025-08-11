CREATE PROCEDURE [dbo].[Pais_Sel_Grid_sp]
        @Descripcion VARCHAR(50) ,
        @Id_Region INT
AS 
        SELECT  P.Id ,
                P.Descripcion ,
                P.Id_Region ,
                P.ts ,
                R.Descripcion Region
        FROM    Pais P
                INNER JOIN Region R
                ON R.Id = P.Id_Region
        WHERE   ( @Descripcion = ''
                  OR ( P.Descripcion LIKE '%' + @Descripcion + '%' )
                )
                AND ( @Id_Region IS NULL
                      OR @Id_Region = P.Id_Region
                    )
        ORDER BY P.Descripcion
