CREATE PROCEDURE [dbo].[TipoTituloAplicacion_Upd_sp]
        @iId INT ,
        @vsDescripcion VARCHAR(50) ,
        @tspts TIMESTAMP
AS 
        UPDATE  TipoTituloAplicacion
        SET     Descripcion = @vsDescripcion
        WHERE   Id = @iId
