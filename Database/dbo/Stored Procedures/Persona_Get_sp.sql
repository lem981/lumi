CREATE PROCEDURE [dbo].[Persona_Get_sp] @iId INT
AS 
        SELECT  *
        FROM    Persona
        WHERE   Id = @iId
