Create Procedure [dbo].[MaterialAcademico_Get_sp]
 
  @iId int 

AS

Select
	*
From MaterialAcademico
Where
	Id = @iId
