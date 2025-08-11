--exec [Envio_ProgramaEdicion_Get_sp] '23'

---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
CREATE  PROC [dbo].[Envio_ProgramaEdicion_Get_sp] 
    @IdSiplac  varchar(50)
AS 

select IdExterno 
FROM PAC_DB.dbo.Trace
where IdInterno in (select EdicionId 
					from  PAC_DB.dbo.PeriodosDeEdicion 
					where ID in(select IdInterno 
								from  PAC_DB.dbo.Trace 
								where IdExterno=@IdSiplac
								and Entidad = 'PeriodoEdicion'
								and ServicioId = 0))
	and Entidad='Producto' 
	and ServicioId=11
	
		-- es el que corresponde a siebel el dynamics es 11 en produccion

