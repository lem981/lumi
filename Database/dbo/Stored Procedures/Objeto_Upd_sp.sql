CREATE PROCEDURE [dbo].[Objeto_Upd_sp]
@iId int ,
@vsObjeto_Nombre varchar (50)

AS


update Objeto
set
	Id = @iId,
	Objeto_Nombre = @vsObjeto_Nombre
where
	Id = @iId
