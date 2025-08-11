CREATE PROCEDURE [dbo].[FacturacionAnual_Upd_sp]
        @iId INT ,
        @vsDescripcion VARCHAR(50) ,
        @tspts TIMESTAMP
AS 
        UPDATE  FacturacionAnual
        SET     Descripcion = @vsDescripcion
        WHERE   Id = @iId
