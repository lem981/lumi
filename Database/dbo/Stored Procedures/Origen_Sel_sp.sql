

CREATE PROCEDURE [dbo].[Origen_Sel_sp]
AS 
        SELECT  Id ,
                TieneConvenio ,
                Descripcion ,
                DescripcionCorta ,
                ts
        FROM    Origen
        order by descripcion
