CREATE PROCEDURE [dbo].[Origen_Upd_sp]
        @iId INT ,
        @bTieneConvenio BIT ,
        @vsDescripcion VARCHAR(100) ,
        @vsDescripcionCorta VARCHAR(50) ,
        @tspts TIMESTAMP
AS 
        UPDATE  Origen
        SET     TieneConvenio = @bTieneConvenio ,
                Descripcion = @vsDescripcion ,
                DescripcionCorta = @vsDescripcionCorta
        WHERE   Id = @iId
                AND ts = @tspts
