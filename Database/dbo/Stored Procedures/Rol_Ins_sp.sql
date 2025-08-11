CREATE PROCEDURE [dbo].[Rol_Ins_sp]
        @vsRol_Nombre VARCHAR(50)
AS 
        INSERT  INTO Rol ( Rol_Nombre )
        VALUES  ( @vsRol_Nombre )

        SELECT  @@Identity
