CREATE PROCEDURE [dbo].[Ciudad_Sel_Grid_sp]
        @Descripcion VARCHAR(50) ,
        @Id_Pais INT
AS 
        SELECT  C.Id ,
                C.Descripcion ,
                C.Id_Pais ,
                C.ts ,
                P.Descripcion Pais
        FROM    Ciudad C
                INNER JOIN Pais P
                ON P.Id = C.Id_Pais
        WHERE   ( @Descripcion = ''
                  OR ( C.Descripcion LIKE '%' + @Descripcion + '%' )
                )
                AND ( @Id_Pais IS NULL
                      OR @Id_Pais = C.Id_Pais
                    )
        ORDER BY C.Descripcion
