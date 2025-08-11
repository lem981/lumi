CREATE PROCEDURE [dbo].[Autoria_ByMaterialAcademico_Sel_sp]
@MaterialAcademicoId INT
AS 
SET nocount ON
SELECT  P.id ,				
D.DescripcionEspanol,
D.DescripcionPortugues,
D.DescripcionIngles,
P.PrimerNombre Nombre ,
P.SegundoNombre ,
P.Apellidos Apellido ,
M.Descripcion Mencion ,
P.Cuil Cuil ,
td.nombre Tipo ,
P.documento docNum ,
P.Procedencia AS Origen ,
MAM.Observaciones ,
MAM.ContratoFirmadoCheckProf ,
MAM.ContratoFirmadoCheckPI ,
MAM.Fecha Fecha ,
MAM.Id_MaterialAcademico ,
MAM.Id_Mencion ,
MAM.Id_Persona ,
D.id Id_Dear,
MAM.Orden
FROM    Persona P
INNER JOIN MaterialAcademico_mencion MAM
ON P.id = MAM.id_Persona
INNER JOIN Mencion M
ON MAM.id_mencion = M.id
LEFT JOIN tipodocumento td
ON P.id_tipoDocumento = td.id
LEFT JOIN DEAR D 
ON MAM.ID_DEAR = D.ID
WHERE   MAM.id_MaterialAcademico = @MaterialAcademicoId
ORDER BY MAM.orden
