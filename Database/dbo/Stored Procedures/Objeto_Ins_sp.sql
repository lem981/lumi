CREATE PROCEDURE [dbo].[Objeto_Ins_sp]
@iId int,
@vsObjeto_Nombre varchar (50)

AS

insert into Objeto
(
	Id,
	Objeto_Nombre
)
values
(
	@iId,
	@vsObjeto_Nombre
)
