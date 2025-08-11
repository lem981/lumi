CREATE PROCEDURE [dbo].[Idioma_Upd_sp]
        @iId INT ,
        @vsDescripcionCorta VARCHAR(2) ,
        @vsDescripcion VARCHAR(50) ,
        @tspts TIMESTAMP
AS 
        UPDATE  Idioma
        SET     DescripcionCorta = @vsDescripcionCorta ,
                Descripcion = @vsDescripcion
        WHERE   Id = @iId
