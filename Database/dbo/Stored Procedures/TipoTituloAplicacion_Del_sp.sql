CREATE PROCEDURE [dbo].[TipoTituloAplicacion_Del_sp] @iId INT
AS 
        DELETE  TipoTituloAplicacion
        WHERE   Id = @iId
