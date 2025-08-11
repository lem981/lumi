CREATE PROCEDURE [dbo].[Dear_Ins_Sp]
@descripcionEspanol VARCHAR(200), @descripcionIngles VARCHAR(200), @descripcionPortugues VARCHAR(200)
AS
INSERT INTO Dear
(DescripcionEspanol,DescripcionIngles, DescripcionPortugues)
VALUES
(@descripcionEspanol, @descripcionIngles, @descripcionPortugues)

SELECT @@IDENTITY
