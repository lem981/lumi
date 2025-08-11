CREATE PROCEDURE [dbo].[SectorEspecifico_Get_sp] @iId INT
AS 
        SELECT  Id ,
                DescripcionSector ,
                DescripcionDetallada ,
                Codigo ,
                ts
        FROM    SectorEspecifico
        WHERE   Id = @iId
