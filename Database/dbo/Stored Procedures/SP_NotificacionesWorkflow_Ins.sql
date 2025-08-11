CREATE PROCEDURE [dbo].[SP_NotificacionesWorkflow_Ins]
@idmaterial INT,@fechaNotificacion datetime , @tipoNotificacion varchar(50),@estado varchar(50), @enviado bit
AS
INSERT INTO dbo.NotificacionesWorkflow

(idmaterial,fechaNotificacion,tipoNotificacion,estado,Enviado_autor,Enviado_Vinculo_Siplac)
VALUES
(@idmaterial,@fechaNotificacion,@tipoNotificacion,@estado,0,0 )

SELECT @@IDENTITY