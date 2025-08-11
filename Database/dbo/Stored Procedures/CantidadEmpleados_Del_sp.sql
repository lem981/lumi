CREATE PROCEDURE [dbo].[CantidadEmpleados_Del_sp] @iId INT
AS 
        DELETE  CantidadEmpleados
        WHERE   Id = @iId
