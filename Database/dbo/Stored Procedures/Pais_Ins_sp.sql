CREATE PROCEDURE [dbo].[Pais_Ins_sp]
        @vsDescripcion VARCHAR(50) ,
        @iId_Region INT
AS 
        INSERT  INTO Pais
                ( Descripcion ,
                  Id_Region
                )
        VALUES  (
                  @vsDescripcion ,
                  @iId_Region
                )
