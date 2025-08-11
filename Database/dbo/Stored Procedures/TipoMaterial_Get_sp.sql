CREATE PROCEDURE [dbo].[TipoMaterial_Get_sp] @iId INT
AS 
        SELECT  *
        FROM    TipoMaterial
        WHERE   Id = @iId
