CREATE PROCEDURE [dbo].[Rol_Funcion_Upd_sp]
        @iRol_Funcion_ID INT ,
        @iRol_ID INT ,
        @iFuncion_ID INT ,
        @tspTS TIMESTAMP
AS 
        UPDATE  Rol_Funcion
        SET     Rol_ID = @iRol_ID ,
                Funcion_ID = @iFuncion_ID
        WHERE   Rol_Funcion_ID = @iRol_Funcion_ID
