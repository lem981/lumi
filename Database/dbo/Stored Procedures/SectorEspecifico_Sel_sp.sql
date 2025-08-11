CREATE PROCEDURE [dbo].[SectorEspecifico_Sel_sp]
AS 
        SELECT  Id ,
                DescripcionSector ,
                DescripcionDetallada ,
                Codigo ,
                ts
        FROM    SectorEspecifico
        ORDER BY DescripcionDetallada
