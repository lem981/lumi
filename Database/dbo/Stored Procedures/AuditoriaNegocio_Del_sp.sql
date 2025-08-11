CREATE PROCEDURE [dbo].[AuditoriaNegocio_Del_sp]
@iId int 

AS

delete AuditoriaNegocio
where
	Id = @iId
