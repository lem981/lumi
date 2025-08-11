

CREATE PROCEDURE dbo.ListaPreciosExcepciones_Get_SP
@idTipoMaterial INT

AS

DECLARE @Columns varchar(max), @query varchar(max)

SET @Columns = (select cast(Replace(Replace((SELECT DESCRIPCION FROM tipoUsuario order by TipoUsuarioDefault desc for xml path),'<row><DESCRIPCION>', '[' ),'</DESCRIPCION></row>', '],' )as varchar(max)))

SET @query = 
'SELECT *
from
(
SELECT CODIGO,PORCENTAJE,TU.DESCRIPCION
FROM MATERIALACADEMICO_LISTAPRECIO MLP
INNER JOIN MATERIALACADEMICO MA ON MLP.ID_MATERIALACADEMICO = MA.ID
INNER JOIN TIPOMATERIAL TM ON MA.ID_TIPOMATERIAL = TM.ID
LEFT JOIN TIPOUSUARIO TU ON MLP.ID_TIPOUSUARIO = TU.ID
WHERE TM.ID = ' + CAST(@idTipoMaterial as varchar(20)) + '
)PO
PIVOT(SUM(PORCENTAJE)FOR DESCRIPCION IN (' + (select substring(@Columns,0, len(@Columns))) + '))as tt 
order by CODIGO'



exec (@query)

