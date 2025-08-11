
CREATE PROCEDURE dbo.MaterialAcademico_Mencion_Sel_sp
AS 
SELECT  Id_MaterialAcademico ,
Id_Persona ,
Id_Mencion ,
Fecha ,
ContratoFirmadoCheckProf ,
Observaciones ,
ContratoFirmadoCheckPI ,
Orden,
id_Dear
FROM MaterialAcademico_Mencion
