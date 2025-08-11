CREATE PROCEDURE [dbo].[FacturacionAnual_Del_sp] @iId INT
AS 
        DELETE  FacturacionAnual
        WHERE   Id = @iId
