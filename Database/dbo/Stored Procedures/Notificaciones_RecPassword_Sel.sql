

CREATE PROCEDURE dbo.Notificaciones_RecPassword_Sel
AS
SELECT * FROM NOTIFICACIONES 
WHERE email_RecuperoPassword <> ''
AND ENVIADO = 0

