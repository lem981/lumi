CREATE PROCEDURE [dbo].[Estado_Upd_sp]
        @iId INT ,
        @vsDescripcion VARCHAR(20) ,
        @tspts TIMESTAMP
AS 
        UPDATE  Estado
        SET     Descripcion = @vsDescripcion
        WHERE   Id = @iId
