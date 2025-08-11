CREATE PROCEDURE [dbo].[CantidadEmpleados_Upd_sp]
        @iId INT ,
        @vsDescripcion VARCHAR(50) ,
        @tspts TIMESTAMP
AS 
        UPDATE  CantidadEmpleados
        SET     Descripcion = @vsDescripcion
        WHERE   Id = @iId
