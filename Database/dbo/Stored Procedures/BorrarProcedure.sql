CREATE PROC [dbo].[BorrarProcedure] 
    @NombreStore varchar(200)
AS 
	DECLARE @sqlCommand varchar(1000)

	IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(@NombreStore ) AND type in (N'P', N'PC'))
	BEGIN
		SET @sqlCommand = 'DROP PROCEDURE ' + @NombreStore 
		EXEC (@sqlCommand)
	END
