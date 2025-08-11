
CREATE PROC [dbo].[Envio_Destinatario_Equipos_Get_sp] 
    @IdDestinatario INT,
    @IdEnvio INT
AS 
	SELECT DISTINCT [Equipo] as NombreEquipo
	FROM   [dbo].[Envio_Destinatario] 
	WHERE  (IdDestinatario = @IdDestinatario OR @IdDestinatario IS NULL) 
	       AND ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
		   AND [Equipo] != ''

