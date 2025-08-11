CREATE PROCEDURE [dbo].[Industria_Sel_sp]
AS 
        SELECT  Id ,
                Codigo ,
                Descripcion ,
                Id_SectorEspecifico ,
                ts
        FROM    Industria
