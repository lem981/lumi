CREATE PROCEDURE [dbo].[CantidadEmpleados_Get_sp] @iId INT
AS 
        SELECT  Id ,
                Descripcion ,
                ts
        FROM    CantidadEmpleados
        WHERE   Id = @iId
