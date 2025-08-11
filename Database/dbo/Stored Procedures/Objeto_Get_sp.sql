CREATE PROCEDURE [dbo].[Objeto_Get_sp]
@iId int 

AS

select
	Id,
	Objeto_Nombre
from Objeto
where
	Id = @iId
