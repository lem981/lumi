CREATE PROCEDURE [dbo].[Origen_Get_sp] @iId INT
AS 
        SELECT  Id ,
                TieneConvenio ,
                Descripcion ,
                DescripcionCorta ,
                ts
        FROM    Origen
        WHERE   Id = @iId
