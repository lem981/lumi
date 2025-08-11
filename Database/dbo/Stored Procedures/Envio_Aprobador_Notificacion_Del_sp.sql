
CREATE PROC [dbo].[Envio_Aprobador_Notificacion_Del_sp] 
    @Id int
AS 
	DELETE
	FROM   [dbo].[Envio_Aprobador_Notificacion]
	WHERE  [Id] = @Id
