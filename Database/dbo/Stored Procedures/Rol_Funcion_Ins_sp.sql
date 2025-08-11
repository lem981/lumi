CREATE PROCEDURE [dbo].[Rol_Funcion_Ins_sp]
        @iRol_ID INT ,
        @iFuncion_ID INT
AS 
        INSERT  INTO Rol_Funcion ( Rol_ID, Funcion_ID )
        VALUES  (
                  @iRol_ID ,
                  @iFuncion_ID
                )
