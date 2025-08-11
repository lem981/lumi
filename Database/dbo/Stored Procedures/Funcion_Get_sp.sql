CREATE PROCEDURE [dbo].[Funcion_Get_sp] @iFuncion_ID INT
AS 
        SELECT  *
        FROM    Funcion
        WHERE   Funcion_ID = @iFuncion_ID
