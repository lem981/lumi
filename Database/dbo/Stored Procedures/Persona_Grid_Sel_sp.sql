
CREATE PROCEDURE dbo.Persona_Grid_Sel_sp
@NombreApellido VARCHAR(200)
AS 
	SELECT  Pe.* ,
		TD.Nombre TipoDocumentoNombre,
        D.DescripcionEspanol Dear
	FROM    Persona Pe
		LEFT JOIN TipoDocumento TD
        ON TD.Id = Pe.Id_TipoDocumento
        LEFT JOIN Dear D 
		ON PE.ID_DEAR = D.ID
	WHERE   Pe.Apellidos + ', ' + Pe.PrimerNombre + ' '
		+ ISNULL(Pe.SegundoNombre, '') LIKE '%' + @NombreApellido + '%'
    ORDER BY Pe.Apellidos ASC , Pe.PrimerNombre ASC
