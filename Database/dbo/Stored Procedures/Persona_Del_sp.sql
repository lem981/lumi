CREATE PROCEDURE [dbo].[Persona_Del_sp] @iId INT
AS 
        DELETE  Persona
        WHERE   Id = @iId
