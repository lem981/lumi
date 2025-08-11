IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID('BorrarProcedure' ) AND type in (N'P', N'PC'))
	DROP PROCEDURE BorrarProcedure
GO	
CREATE PROC [dbo].[BorrarProcedure] 
    @NombreStore varchar(200)
AS 
	DECLARE @sqlCommand varchar(1000)

	IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(@NombreStore ) AND type in (N'P', N'PC'))
	BEGIN
		SET @sqlCommand = 'DROP PROCEDURE ' + @NombreStore 
		EXEC (@sqlCommand)
	END
GO

CREATE PROC [dbo].[AD_Aprobador_Get_sp] 
    @IdAprobador INT
AS 
	SELECT [IdAprobador], [Apellido], [Nombre], [E-mail] 
	FROM   [dbo].[AD_Aprobador] 
	WHERE  ([IdAprobador] = @IdAprobador OR @IdAprobador IS NULL) 
GO

CREATE PROC [dbo].[AD_Aprobador_Ins_sp] 
    @IdAprobador int,
    @Apellido varchar(200),
    @Nombre varchar(200),
    @Email varchar(200)
AS
	INSERT INTO [dbo].[AD_Aprobador] ([Apellido], [Nombre], [E-mail])
	SELECT @Apellido, @Nombre, @Email
GO

CREATE PROC [dbo].[AD_Aprobador_Upd_sp] 
    @IdAprobador int,
    @Apellido varchar(200),
    @Nombre varchar(200),
    @Email varchar(200)
AS 
	UPDATE [dbo].[AD_Aprobador]
	SET    [Apellido] = @Apellido, [Nombre] = @Nombre, [E-mail] = @Email
	WHERE  [IdAprobador] = @IdAprobador
GO

CREATE PROC [dbo].[AD_Aprobador_Del_sp] 
    @IdAprobador int
AS 
	DELETE
	FROM   [dbo].[AD_Aprobador]
	WHERE  [IdAprobador] = @IdAprobador
GO

----------------------------------------------------------------------------------------
----------------------------------------------------------------------------------------

