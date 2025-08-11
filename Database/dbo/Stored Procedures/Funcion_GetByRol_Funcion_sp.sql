
CREATE PROCEDURE [dbo].[Funcion_GetByRol_Funcion_sp]
	@Rol_Nombre varchar(8000),
	@Funcion_Referencia varchar(100)	
	
AS

Select 
	F.*
from Funcion F
inner join Rol_funcion Rf on F.Funcion_id = Rf.Funcion_id 
inner join Rol R on Rf.Rol_Id = R.Rol_id
where exists ( select Funcion_id from Funcion f1
			where replace(replace(f1.Funcion_Referencia,'?isManual=0',''),'?isManual=1','') = @Funcion_Referencia and (f.funcion_Padre_id = f1.funcion_id or f.funcion_Id = f1.Funcion_id ) )
 
and Exists (select * from dbo.function_string_to_table(@Rol_Nombre,'|') where data = R.Rol_Nombre)
group by F.Funcion_id, Funcion_Nombre,Funcion_Referencia,Funcion_Padre_id,Funcion_Nivel_Menu, Funcion_EsMenu,F.TS,Funcion_Orden, Orden_Jerarquico
