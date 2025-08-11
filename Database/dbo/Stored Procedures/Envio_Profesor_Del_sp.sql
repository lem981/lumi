CREATE PROC [dbo].[Envio_Profesor_Del_sp] 
    @IdProfesor int
AS 
	DELETE
	FROM   [dbo].[Envio_Profesor]
	WHERE [IdProfesor] = @IdProfesor
