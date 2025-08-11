CREATE PROC [dbo].[Envio_Material_GetOrigen_sp]
	@IdMaterial INT
AS
SELECT o.Descripcion 'Origen'
FROM [dbo].[MaterialAcademico] ma inner join Origen o on o.Id= ma.Id_Origen
WHERE ma.Id = @IdMaterial
