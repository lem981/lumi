CREATE PROCEDURE [dbo].[Mencion_Upd_sp]
        @iId INT ,
        @vsDescripcion VARCHAR(50) ,
        @bFirmaContrato BIT ,
        @iOrden INT
AS 
        UPDATE  Mencion
        SET     Descripcion = @vsDescripcion ,
                FirmaContrato = @bFirmaContrato ,
                Orden = @iOrden
        WHERE   Id = @iId
