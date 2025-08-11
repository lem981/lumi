CREATE PROCEDURE [dbo].[GestionDeCambio_GetBody_sp] 
	-- Add the parameters for the stored procedure here
	@IdPrograma int,
	@IdModulo int,
	@IdMateria int,
	@FechaGestion datetime
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	DECLARE @Fecha datetime;
	SET @Fecha = convert(datetime,CONVERT(varchar(10), @FechaGestion, 103),103);

	SELECT TOP 1 BodyMail AS NOTIFICACION, En.CampusVirtual
	FROM Envio_Destinatario_GC_Notificacion  EDGCN
	INNER JOIN Envio EN
	ON EDGCN.IdEnvio = EN.IdEnvio
	WHERE 
	(EN.IdPrograma = @IdPrograma and EN.IdModulo = @IdModulo and EN.IdMateria = @IdMateria and EN.IdEstado = 7)
	AND (FechaAlta >= @Fecha AND FechaAlta < dateadd(dd, 1, @Fecha))
END
