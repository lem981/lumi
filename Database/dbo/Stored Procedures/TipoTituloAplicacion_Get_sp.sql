CREATE PROCEDURE [dbo].[TipoTituloAplicacion_Get_sp] @iId INT
AS 
        SELECT  Id ,
                Descripcion ,
                ts
        FROM    TipoTituloAplicacion
        WHERE   Id = @iId
