CREATE PROCEDURE [dbo].[Ciudad_Upd_sp]
        @iId INT ,
        @vsDescripcion VARCHAR(50) ,
        @iId_Pais INT ,
        @tspts TIMESTAMP
AS 
        UPDATE  Ciudad
        SET     Descripcion = @vsDescripcion ,
                Id_Pais = @iId_Pais
        WHERE   Id = @iId
                AND ts = @tspts
