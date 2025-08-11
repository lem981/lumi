CREATE PROCEDURE [dbo].[Mencion_Sel_sp]
AS 
        SELECT  Id ,
                Descripcion ,
                FirmaContrato ,
                ts ,
                Orden
        FROM    Mencion
