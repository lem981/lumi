CREATE PROCEDURE [dbo].[TipoTituloAplicacion_Sel_sp]
AS 
        SELECT  Id ,
                Descripcion ,
                ts
        FROM    TipoTituloAplicacion
