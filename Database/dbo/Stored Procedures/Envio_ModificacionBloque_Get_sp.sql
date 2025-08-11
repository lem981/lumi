CREATE PROC [dbo].[Envio_ModificacionBloque_Get_sp] 
    @TipoCambio INT,
    @IdBloque INT,
    @IdSiplac INT,
    @IdEnvio INT	
AS 
	DECLARE @IdEstado INT;
	DECLARE @FechaEnviado DATETIME;
	
	--Obtengo el estado actual del envio.
	SET @IdEstado = (select IdEstado from Envio where IdEnvio = @IdEnvio);
	
	--Si el estado es igual a "Enviado", obtengo la fecha en que paso a "Enviado".
	IF(@IdEstado = 7)
	BEGIN
		set @FechaEnviado = (SELECT Fecha FROM Envio_Estado_Log EEL
		INNER JOIN Envio EN
		ON EEL.IdEnvio = EN.IdEnvio
		WHERE EN.IdEnvio = @IdEnvio
		AND EEL.IdEstadoNuevo = 7)
	END


	SELECT IdCambio,TipoCambio,IdBloque, IdSiplac, IdEnvio, Fecha
	FROM   [dbo].[Envio_ModificacionBloque]  
	WHERE  (IdEnvio = @IdEnvio OR @IdEnvio IS NULL) 
	       AND (IdSiplac = @IdSiplac OR @IdSiplac IS NULL) 
	       AND (IdBloque = @IdBloque OR @IdBloque IS NULL) 
	       AND (TipoCambio = @TipoCambio OR @TipoCambio IS NULL)
	       AND  Fecha > @FechaEnviado --Solo muestro la GC si la fecha de la modificacion es postior a la fecha de envio

