CREATE PROCEDURE [dbo].[FuenteContexto_Upd_sp]
        @iId INT ,
        @vsDescripcion VARCHAR(50) ,
        @tspts TIMESTAMP
AS 
        UPDATE  FuenteContexto
        SET     Descripcion = @vsDescripcion
        WHERE   Id = @iId
