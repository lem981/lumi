CREATE PROCEDURE [dbo].[FacturacionAnual_Sel_sp]
AS 
        SELECT  Id ,
                Descripcion ,
                ts
        FROM    FacturacionAnual
