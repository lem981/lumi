
CREATE PROCEDURE dbo.MaterialAcademico_Mencion_Get_sp
@iId_MaterialAcademico INT ,@iId_Persona INT ,@iId_Mencion INT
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
WHERE Id_MaterialAcademico = @iId_MaterialAcademico
AND Id_Persona = @iId_Persona
AND Id_Mencion = @iId_Mencion
