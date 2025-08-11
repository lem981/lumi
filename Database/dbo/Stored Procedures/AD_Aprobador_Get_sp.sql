
CREATE PROC [dbo].[AD_Aprobador_Get_sp] 
    @IdAprobador INT
AS 
	SELECT [IdAprobador], [Apellido], [Nombre], [E-mail] 
	FROM   [dbo].[AD_Aprobador] 
	WHERE  ([IdAprobador] = @IdAprobador OR @IdAprobador IS NULL) 
