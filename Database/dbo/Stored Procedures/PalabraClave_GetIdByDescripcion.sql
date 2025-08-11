
CREATE PROCEDURE [dbo].[PalabraClave_GetIdByDescripcion] @sDescripcion VARCHAR(50)
AS 
        SELECT  Top 1 Id, Descripcion, Ts
        FROM    PalabraClave
        WHERE   ltrim(rtrim(Descripcion)) = ltrim(rtrim(@sDescripcion))
        ORDER BY Id ASC

