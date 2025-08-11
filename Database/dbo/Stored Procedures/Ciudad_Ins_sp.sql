CREATE PROCEDURE [dbo].[Ciudad_Ins_sp]
        @vsDescripcion VARCHAR(50) ,
        @iId_Pais INT
AS 
        INSERT  INTO Ciudad ( Descripcion, Id_Pais )
        VALUES  (
                  @vsDescripcion ,
                  @iId_Pais

                )
