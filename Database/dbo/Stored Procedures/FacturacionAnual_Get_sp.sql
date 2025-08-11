CREATE PROCEDURE [dbo].[FacturacionAnual_Get_sp] @iId INT
AS 
        SELECT  Id ,
                Descripcion ,
                ts
        FROM    FacturacionAnual
        WHERE   Id = @iId
