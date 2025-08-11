CREATE PROCEDURE Envio_Notificacion_Operativa_Enviada_Upd_Sp
@Id INT,
@BodyMail VARCHAR(max)
AS

UPDATE dbo.Envio_Notificacion_Operativa SET FechaUltimaNotificacion = GETDATE(), BodyMail = @BodyMail
		WHERE Id = @Id