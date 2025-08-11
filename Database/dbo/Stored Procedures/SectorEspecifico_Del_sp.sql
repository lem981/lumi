CREATE PROCEDURE [dbo].[SectorEspecifico_Del_sp] @iId INT
AS 
        DELETE  SectorEspecifico
        WHERE   Id = @iId
