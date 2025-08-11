CREATE PROCEDURE [dbo].[Region_Upd_sp]
        @iId INT ,
        @vsDescripcion VARCHAR(50) ,
        @tspts TIMESTAMP
AS 
        UPDATE  Region
        SET     Descripcion = @vsDescripcion
        WHERE   Id = @iId
                AND ts = @tspts
