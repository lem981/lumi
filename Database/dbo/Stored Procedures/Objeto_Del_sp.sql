CREATE PROCEDURE [dbo].[Objeto_Del_sp]
@iId int 

AS

delete Objeto
where
	Id = @iId
