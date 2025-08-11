CREATE PROCEDURE [dbo].[TipoMaterial_Del_sp] @iId INT
AS 
        DELETE  TipoMaterial
        WHERE   Id = @iId
