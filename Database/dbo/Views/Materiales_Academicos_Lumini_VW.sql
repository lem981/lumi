


CREATE VIEW [dbo].[Materiales_Academicos_Lumini_VW]
AS 

SELECT 
  A.ID, A.Codigo, A.Titulo
  ,A.ISBN
  , CASE WHEN A.ISBN = '' THEN 'N' ELSE 'S' END AS Marca_ISBN
  ,FechaEscritura
  ,E.Descripcion AS Idioma, F.Descripcion AS Tipo_Material 
  ,EST.Descripcion AS EstadoMaterial
  ,C.ID_SGPRH AS ID_Profesor_Lumini
  ,B.ID_Persona
  ,C.Apellidos, C.PrimerNombre
  ,CASE WHEN C.Email = '' OR  C.Email IS NULL THEN 'NA' ELSE C.Email End AS Email
  ,D.Descripcion AS Tipo_Autor
  ,O.Descripcion AS Origen
  ,CASE WHEN A.FechaVto = '1900-01-01 00:00:00.000' THEN NULL ELSE A.FechaVto END AS FechaVto 
  ,CAST(A.Activo AS INT) AS Activo  
  ,CAST(A.MaterialProvisorio AS INT) AS MaterialProvisorio
  ,A.FechaCambioEstado AS FechaInactivo   -- es la fecha del último cambio de estado
  ,ISNULL(A.NroPaginas, 0) AS NroPaginas
  ,ISNULL(A.Abstract, '') AS Abstract
  ,ISNULL(A.EmpresaProtagonista, '') AS EmpresaProtagonista
  ,isnull(RE.Descripcion,'NI') AS Region
  ,isnull(CI.Descripcion,'NI') AS Ciudad
  ,isnull(PA.Descripcion,'NI') AS Pais
  ,isnull(IND.Descripcion,'NI') AS Industria
  ,isnull(SE.DescripcionSector,'NI') AS Sector
  ,CASE WHEN AUD.[Fecha] IS NULL THEN '' ELSE convert(varchar, AUD.[Fecha], 111) end AS Fecha_Inactivacion 
  ,ISNULL(AUD.[UsuarioNT],'') User_Inactivacion
  , FechaCatalogacionCopyright AS Fecha_Catalogación
FROM [dbo].[MaterialAcademico] A
left JOIN dbo.MaterialAcademico_Mencion B
ON A.Id = B.Id_MaterialAcademico
left JOIN dbo.Persona C
ON B.Id_Persona = C.Id
left JOIN dbo.Mencion D
ON D.Id = B.Id_Mencion
INNER JOIN dbo.Idioma E
ON A.Id_Idioma = E.Id
INNER JOIN dbo.TipoMaterial F
ON A.Id_TipoMaterial = F.Id
INNER JOIN  dbo.Origen O
ON A.Id_Origen = O.Id 
INNER JOIN dbo.Estado EST
ON EST.Id = A.Id_Estado 
LEFT JOIN dbo.Region RE
ON A.Id_Region = RE.Id
LEFT JOIN dbo.Ciudad CI
ON A.Id_Ciudad = CI.Id
LEFT JOIN dbo.Pais PA
ON CI.Id_Pais = PA.Id
LEFT JOIN dbo.Industria IND
ON A.Id_Industria = IND.Id
LEFT JOIN dbo.SectorEspecifico SE
ON IND.Id_SectorEspecifico = SE.Id
left JOIN [dbo].[AuditoriaNegocio] AUD
ON AUD.Propiedad = 'Activo' AND AUD.[Id_DatoNegocio] = A.ID
-- WHERE A.Activo = 1 -- Baja Logica - 1 Indica que el material esta activo


