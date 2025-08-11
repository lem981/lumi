
CREATE PROC [dbo].[Envio_Secretaria_Notificacion_Del_sp] 
    @Id int
AS 
	DELETE
	FROM   [dbo].[Envio_Secretaria_Notificacion]
	WHERE  [Id] = @Id
