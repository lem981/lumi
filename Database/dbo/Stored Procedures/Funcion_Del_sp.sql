CREATE PROCEDURE [dbo].[Funcion_Del_sp] @iFuncion_ID INT
AS 
        DELETE  Funcion
        WHERE   Funcion_ID = @iFuncion_ID
