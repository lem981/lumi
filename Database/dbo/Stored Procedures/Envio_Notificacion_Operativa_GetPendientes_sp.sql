
CREATE PROCEDURE [dbo].[Envio_Notificacion_Operativa_GetPendientes_sp]
AS


SELECT eno.[Id]
      ,eno.[IdEnvio]
      ,eno.[IdDestinatario]
      ,eno.[FechaAlta]
      ,eno.[FechaUltimaNotificacion]
      ,eno.[BodyMail]
      ,eno.[ExisteAD]
      ,eno.[PasswordValida]
      ,eno.[MailValido]
      ,eno.[DestinatariosValidos]
      ,e.[Programa]
      ,e.[Modulo]
      ,e.[Materia]
      ,ed.[ADNickName]
      ,ed.[Apellido]
      ,ed.[SegundoNombre]
      ,ed.[Nombre]
      ,ed.[TipoDocumento]
      ,ed.[Documento]
      ,ed.[E-mail]
  FROM [dbo].[Envio_Notificacion_Operativa] eno
		INNER JOIN dbo.Envio e ON e.IdEnvio = eno.IdEnvio
		INNER JOIN dbo.Envio_Destinatario ed ON ed.IdDestinatario = eno.IdDestinatario
  WHERE (eno.FechaUltimaNotificacion IS NULL OR eno.FechaAlta >= (GETDATE() -5)) AND eno.Activa = 1
  ORDER BY e.IdEnvio ASC