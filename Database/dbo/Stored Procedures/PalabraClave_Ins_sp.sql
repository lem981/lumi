CREATE PROCEDURE [dbo].[PalabraClave_Ins_sp]
        @vsDescripcion VARCHAR(100)
AS 
        INSERT  INTO PalabraClave ( Descripcion )
        VALUES  ( @vsDescripcion )
