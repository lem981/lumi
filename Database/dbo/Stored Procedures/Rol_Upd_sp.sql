CREATE PROCEDURE [dbo].[Rol_Upd_sp]
        @iRol_ID INT ,
        @vsRol_Nombre VARCHAR(50) ,
        @tspTS TIMESTAMP
AS 
        UPDATE  Rol
        SET     Rol_Nombre = @vsRol_Nombre
        WHERE   Rol_ID = @iRol_ID
