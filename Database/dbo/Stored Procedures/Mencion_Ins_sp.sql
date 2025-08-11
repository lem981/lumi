CREATE PROCEDURE [dbo].[Mencion_Ins_sp]
        @vsDescripcion VARCHAR(50) ,
        @bFirmaContrato BIT ,
        @iOrden INT
AS 
        INSERT  INTO Mencion
                ( Descripcion ,
                  FirmaContrato ,
                  Orden
                )
        VALUES  (
                  @vsDescripcion ,
                  @bFirmaContrato ,
                  @iOrden
                )
