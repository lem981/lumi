CREATE PROCEDURE [dbo].[Estado_Ins_sp]
        @vsDescripcion VARCHAR(20)
AS 
        INSERT  INTO Estado ( Descripcion )
        VALUES  ( @vsDescripcion )
