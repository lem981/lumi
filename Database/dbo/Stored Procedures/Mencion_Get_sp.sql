CREATE PROCEDURE [dbo].[Mencion_Get_sp] @iId INT
AS 
        SELECT  Id ,
                Descripcion ,
                FirmaContrato ,
                ts ,
                Orden
        FROM    Mencion
        WHERE   Id = @iId
