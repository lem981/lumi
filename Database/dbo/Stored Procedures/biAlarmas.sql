-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE biAlarmas
	-- Add the parameters for the stored procedure here
	(@Alarma int, @idMaterial int)
	
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	Update NotificacionesWorkflow
	set Enviado_autor = Case When @Alarma = 1 Then 1 Else Enviado_autor End ,
		Enviado_Vinculo_Siplac =  Case When @Alarma = 2 Then 1 Else Enviado_Vinculo_Siplac End
	where idMaterial = @idMaterial
	
END