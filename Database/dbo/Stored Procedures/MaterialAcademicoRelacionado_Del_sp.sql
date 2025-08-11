CREATE PROCEDURE [dbo].[MaterialAcademicoRelacionado_Del_sp] @iId INT
AS 
        DELETE  MaterialAcademicoRelacionado
        WHERE   Id = @iId
