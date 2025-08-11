CREATE PROCEDURE Envio_Notificacion_Operativa_Del_sp
@Id INT
AS
BEGIN

DELETE FROM [Envio_Notificacion_Operativa]
      WHERE ID = @Id
      
END




