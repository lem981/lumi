CREATE PROCEDURE [dbo].[GrupoAcademico_Upd_sp]
        @iId INT ,
        @vsDescripcion VARCHAR(50) ,
        @tspts TIMESTAMP
AS 
        UPDATE  GrupoAcademico
        SET     Descripcion = @vsDescripcion
        WHERE   Id = @iId
