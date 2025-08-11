CREATE PROCEDURE [dbo].[Industria_Get_sp] @iId INT
AS 
        SELECT  Id ,
                Codigo ,
                Descripcion ,
                Id_SectorEspecifico ,
                ts
        FROM    Industria
        WHERE   Id = @iId
