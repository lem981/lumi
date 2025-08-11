
CREATE PROCEDURE [dbo].[TipoCambio_Upd_sp]  
  @iId int, 
  @dtFecha datetime,  
  @dParidad decimal(18,4)
AS
set @dtFecha = (cast( convert(char,@dtFecha,103)as datetime))
UPDATE TipoCambio
SET
	Fecha = @dtFecha,
	Paridad = @dParidad
WHERE Id = @iId

