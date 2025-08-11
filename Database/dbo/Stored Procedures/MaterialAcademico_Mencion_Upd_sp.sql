
CREATE PROCEDURE dbo.MaterialAcademico_Mencion_Upd_sp
@iId_MaterialAcademico INT ,
@iId_Persona INT ,
@iId_Mencion INT ,
@dtFecha DATETIME ,
@bContratoFirmadoCheckProf BIT ,
@vsObservaciones VARCHAR(200) ,
@bContratoFirmadoCheckPI BIT ,
@iOrden INT
AS 
UPDATE  MaterialAcademico_Mencion
SET     Fecha = @dtFecha ,
ContratoFirmadoCheckProf = @bContratoFirmadoCheckProf ,
Observaciones = @vsObservaciones ,
ContratoFirmadoCheckPI = @bContratoFirmadoCheckPI ,
Orden = @iOrden
WHERE   Id_MaterialAcademico = @iId_MaterialAcademico
AND Id_Persona = @iId_Persona
AND Id_Mencion = @iId_Mencion
