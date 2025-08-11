CREATE PROCEDURE [dbo].[UsuarioIntellisense_Sel_sp]
AS
SELECT 
REPLACE(
REPLACE(
REPLACE(
	(SELECT usuario_nombre + ' ' + Usuario_SegundoNombre COLLATE Latin1_General_CS_AS_KS_WS  FROM UsuarioIAEPublishing FOR XML PATH)
	,'<row>', '"' ),'</row>','",'),',,',',') 
	
SELECT 
REPLACE(
REPLACE(
REPLACE(
	(SELECT usuario_apellido row FROM UsuarioIAEPublishing FOR XML PATH)
	,'<row><row>', '"' ),'</row></row>','",'),',,',',') COLLATE Latin1_General_CS_AS_KS_WS 

SELECT 
REPLACE(
REPLACE(
REPLACE(
	(SELECT usuario_Email row FROM UsuarioIAEPublishing FOR XML PATH)
	,'<row><row>', '"' ),'</row></row>','",'),',,',',') COLLATE Latin1_General_CS_AS_KS_WS

SELECT 
REPLACE(
REPLACE(
REPLACE(
	(SELECT descripcion row FROM TipoUsuario FOR XML PATH)
	,'<row><row>', '"' ),'</row></row>','",'),',,',',') COLLATE Latin1_General_CS_AS_KS_WS 
