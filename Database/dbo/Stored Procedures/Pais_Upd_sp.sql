CREATE PROCEDURE [dbo].[Pais_Upd_sp]
        @iId INT ,
        @vsDescripcion VARCHAR(50) ,
        @iId_Region INT ,
        @tspts TIMESTAMP
AS 
        UPDATE  Pais
        SET     Descripcion = @vsDescripcion ,
                Id_Region = @iId_Region
        WHERE   Id = @iId
                AND ts = @tspts
