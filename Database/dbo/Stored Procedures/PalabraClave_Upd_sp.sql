CREATE PROCEDURE [dbo].[PalabraClave_Upd_sp]
        @iId INT ,
        @vsDescripcion VARCHAR(100) ,
        @tspts TIMESTAMP
AS 
        UPDATE  PalabraClave
        SET     Descripcion = @vsDescripcion
        WHERE   Id = @iId
