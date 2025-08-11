
Create PROCEDURE [dbo].[DocumentosRango_Get_sp]
AS
SELECT top 1 * FROM DocumentosBK_Rango order by id DESC
