
CREATE PROC [dbo].[AD_Aprobador_Del_sp] 
    @IdAprobador int
AS 
	DELETE
	FROM   [dbo].[AD_Aprobador]
	WHERE  [IdAprobador] = @IdAprobador
