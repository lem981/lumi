CREATE PROCEDURE [dbo].[TipoCambio_Ins_sp]  
  @dtFecha datetime,  
  @dParidad decimal(18,4)
AS

IF EXISTS(select * from tipoCambio where year(fecha) = year(@dtFecha) and month(fecha) = month(@dtFecha) and day(fecha) = day(@dtFecha))
BEGIN
	RAISERROR ('Solo se permite un tipo cambio por fecha',1,1)
END
ELSE
BEGIN
INSERT INTO TipoCambio
(Fecha,	Paridad)
VALUES
(@dtFecha, @dParidad)
END
SELECT @@IDENTITY

