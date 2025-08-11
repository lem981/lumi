
CREATE PROCEDURE [dbo].[Notificaciones_Ins_SP]
@idDRM UNIQUEIDENTIFIER, @emailRecuperoPassword varchar(max),@ActualizarOPN bit
AS
INSERT INTO dbo.Notificaciones
(IdDRM,FechaAlta,Enviado,email_RecuperoPassword, ActualizarOPN)
VALUES
(@idDRM,getdate(),0,@emailRecuperoPassword,@ActualizarOPN )

SELECT @@IDENTITY
