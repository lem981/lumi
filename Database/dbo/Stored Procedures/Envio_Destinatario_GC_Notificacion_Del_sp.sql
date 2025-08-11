
CREATE PROC [dbo].[Envio_Destinatario_GC_Notificacion_Del_sp] 
    @Id int
AS 
	DELETE
	FROM   [dbo].[Envio_Destinatario_GC_Notificacion]
	WHERE  [Id] = @Id
