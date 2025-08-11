CREATE Procedure [dbo].[MaterialAcademico_Casoteca_Upd_sp]
@vaNombreArchivo varchar(500),
@vbDocumento varbinary(max) ,
@nvContentType nvarchar (200),
@vaTipoArchivo varchar(10)

AS

-- Acá seteo si es operativo
Declare @esOperativo int
set @esOperativo = 1


-- Aca obtengo el id de Casoteca desde el nombre del archivo
Declare @UNIDCasoteca nvarchar(50)
set @UNIDCasoteca = @vaNombreArchivo


-- Aca obtengo el id del material academico desde el UNIDCasoteca
Declare @idMaterialAcademico int

Select
	@idMaterialAcademico = Id
From
	MaterialAcademico
Where
	UNIDCasoteca = @UNIDCasoteca


-- Aca hago el update del campo documento del material
If @esOperativo = 1 Begin
	Update
		MaterialAcademico
	Set
		Documento = @vbDocumento,
		DocumentoExtension = @nvContentType,
		DocumentoNombre = @vaNombreArchivo + '.' + @vaTipoArchivo,
		DocumentoFechaUpload = getdate()
	Where
		Id = @idMaterialAcademico
End Else If @esOperativo = 0 Begin
	Update
		MaterialAcademico
	Set
		DocumentoPDF = @vbDocumento
	Where
		Id = @idMaterialAcademico
End
