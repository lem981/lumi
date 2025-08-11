CREATE PROCEDURE [dbo].[CantidadEmpleados_Sel_sp]
AS 
        SELECT  Id ,
                Descripcion ,
                ts
        FROM    CantidadEmpleados
