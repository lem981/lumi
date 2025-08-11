CREATE PROCEDURE [dbo].[MaterialAcademicoIESEUpdate_sp]  
    @documentoPdf VARBINARY(MAX)
AS 
BEGIN
	DECLARE @Id INT;
    DECLARE @DocumentoPdfToUpdate VARBINARY(MAX);

    DECLARE MaterialAcademicoCursor CURSOR FOR
        SELECT Id
        FROM MaterialAcademico 
        WHERE Id_Origen = 80 AND (Id_TipoMaterial = 4 OR Id_TipoMaterial = 3);

    OPEN MaterialAcademicoCursor;

    FETCH NEXT FROM MaterialAcademicoCursor INTO @Id;

    WHILE @@FETCH_STATUS = 0
    BEGIN

		UPDATE MaterialAcademico
        SET DocumentoPDF = @documentoPdf
        WHERE Id = @Id;

		UPDATE MaterialAcademico
        SET Documento = @documentoPdf
        WHERE Id = @Id;

		UPDATE MaterialAcademico
        SET DocumentoNombre = 'BAJAR  MATERIAL  DEL  IESE.pdf'
        WHERE Id = @Id;

    FETCH NEXT FROM MaterialAcademicoCursor INTO @Id;
    END

    CLOSE MaterialAcademicoCursor;
    DEALLOCATE MaterialAcademicoCursor;

END