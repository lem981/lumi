CREATE PROCEDURE [dbo].[SectorEspecifico_Upd_sp]
        @iId INT ,
        @vsDescripcionSector VARCHAR(100) ,
        @vsDescripcionDetallada VARCHAR(100) ,
        @vsCodigo VARCHAR(5) ,
        @tspts TIMESTAMP
AS 
        UPDATE  SectorEspecifico
        SET     DescripcionSector = @vsDescripcionSector ,
                DescripcionDetallada = @vsDescripcionDetallada ,
                Codigo = @vsCodigo
        WHERE   Id = @iId
