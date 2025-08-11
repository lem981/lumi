CREATE PROCEDURE [dbo].[Dear_Upd_Sp]
@id INT, @descripcionEspanol VARCHAR(200), @descripcionIngles VARCHAR(200), @descripcionPortugues VARCHAR(200)
AS
UPDATE Dear
SET	DescripcionEspanol = @descripcionEspanol,
DescripcionIngles = @descripcionIngles,
DescripcionPortugues = @descripcionPortugues
WHERE id = @id
