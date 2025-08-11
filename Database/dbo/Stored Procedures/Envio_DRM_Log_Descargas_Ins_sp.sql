
CREATE PROCEDURE [dbo].[Envio_DRM_Log_Descargas_Ins_sp]
	@ArrayOfDescargas XML -- N'<ArrayOfDescargas><Descarga><IdEnvio>200</IdEnvio><IdPrograma>54537</IdPrograma><IdModulo>8</IdModulo><FechaBloque>2015-03-01</FechaBloque><FechaGrilla>20150404</FechaGrilla><IdBloque>7</IdBloque><IdMaterial>mat</IdMaterial><FechaDescarga>20150620</FechaDescarga><Usuario>pbalogh</Usuario><VersionCarpeta>2</VersionCarpeta></Descarga></ArrayOfDescargas>'
AS 
BEGIN

INSERT Envio_DRM_Log_Descargas
				   (IdEnvio
				   ,FechaGrilla
				   ,IdMaterial
				   ,FechaDescarga
				   ,Usuario)
				SELECT
					ParamValues.ITEM.value('IdEnvio[1]','INT') as IdEnvio,
					CASE WHEN (ParamValues.ITEM.value('FechaGrilla[1]','DATETIME')) = '1900-01-01' then NULL ELSE ParamValues.ITEM.value('FechaGrilla[1]','DATETIME') END FechaGrilla,
					CASE WHEN (ParamValues.ITEM.value('IdMaterial[1]','INT')) = -1 then NULL ELSE ParamValues.ITEM.value('IdMaterial[1]','INT') END IdMaterial,
					ParamValues.ITEM.value('FechaDescarga[1]','DATETIME') as FechaDescarga,
					ParamValues.ITEM.value('Usuario[1]','VARCHAR(100)') as Usuario
				FROM @ArrayOfDescargas.nodes('/ArrayOfDescargas/Descarga') as ParamValues(ITEM)
	
END

