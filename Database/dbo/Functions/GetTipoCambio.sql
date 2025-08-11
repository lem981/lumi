CREATE FUNCTION dbo.GetTipoCambio
(@Fecha datetime)
RETURNS DECIMAL(18,4)
AS
BEGIN
DECLARE @TipoCambio DECIMAL(18,4)

	IF EXISTS ( SELECT Paridad from tipoCambio
						WHERE year(Fecha) = year(@Fecha)
						AND month(Fecha) = month(@Fecha)
						AND day(Fecha) = day (@Fecha))
	BEGIN					
		SET @TipoCambio = ( SELECT Paridad from tipoCambio
							WHERE year(Fecha) = year(@Fecha)
							AND month(Fecha) = month(@Fecha)
							AND day(Fecha) = day (@Fecha))
	END
	ELSE
	BEGIN
		SET @TipoCambio = ( SELECT TOP 1 Paridad
							FROM tipoCambio
							ORDER BY FECHA DESC)
	END					
RETURN @TipoCambio
END
