CREATE PROCEDURE [dbo].[Region_Ins_sp]
        @vsDescripcion VARCHAR(50)
AS 
        INSERT  INTO Region ( Descripcion )
        VALUES  ( @vsDescripcion )
