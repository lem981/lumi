
CREATE PROCEDURE dbo.MaterialAcademico_Mencion_Ins_sp
@iId_MaterialAcademico INT ,
@iId_Persona INT ,
@iId_Mencion INT ,
@dtFecha DATETIME ,
@bContratoFirmadoCheckProf BIT ,
@vsObservaciones VARCHAR(200) ,
@bContratoFirmadoCheckPI BIT ,
@iOrden INT,
@idDear INT

AS 
INSERT  INTO MaterialAcademico_Mencion
( Id_MaterialAcademico ,
Id_Persona ,
Id_Mencion ,
Fecha ,
ContratoFirmadoCheckProf ,
Observaciones ,
ContratoFirmadoCheckPI ,
Orden,
id_Dear
)
VALUES  
(@iId_MaterialAcademico ,
@iId_Persona ,
@iId_Mencion ,
@dtFecha ,
@bContratoFirmadoCheckProf ,
@vsObservaciones ,
@bContratoFirmadoCheckPI ,
@iOrden,
@idDear
)
