
CREATE PROCEDURE [dbo].[SP_ListaPrecios_Get_SP]
@PermiteEditar bit
AS

declare @Columns varchar(max), @query varchar(max)

SET @Columns = (select cast(Replace(Replace((SELECT DESCRIPCION FROM tipoUsuario order by TipoUsuarioDefault desc for xml path),'<row><DESCRIPCION>', '[' ),'</DESCRIPCION></row>', '],' )as varchar(max)))

SET @query = '
SELECT  TMaterial [T.Material], ' +  (select substring(@Columns,0, len(@Columns))) + ', case when ' + cast( @PermiteEditar as char(1)) + ' = 0 then null else' + char(39) + 
  '<a style="Color:Blue; Text-align" href="./EditarPrecios.aspx?id=' + char(39) +'+ cast(id as varchar(20))+ ' + char(39) + '"><img src="Imagenes/icon_editar.gif" id="img1" runat="server" /></a>' + char(39) + ' end editar,
' + char(39) + '<a  style="Color:Blue; text-align:center;" onclick="javascript:itemSelect(' + char(39) +'+ cast(id as varchar(20))+ ' + char(39) + ')">Ver</a>' + char(39) + ' Ver
FROM 
(
SELECT TM.id, TM.Descripcion TMaterial, TU.DESCRIPCION,TMP.PRECIOUSD
FROM TipoMaterial Tm
inner join TipoMaterial_ListaPrecio Tmp on Tm.id = Tmp.id_TipoMaterial
inner join TipoUsuario Tu on Tmp.id_TipoUsuario = Tu.id
)PO
PIVOT(SUM(PRECIOUSD)FOR DESCRIPCION IN (' + (select substring(@Columns,0, len(@Columns))) + '))as tt 
order by TMaterial'
--print (@query)
exec (@query)

