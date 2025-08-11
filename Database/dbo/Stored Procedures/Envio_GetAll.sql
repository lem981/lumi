CREATE PROCEDURE [dbo].[Envio_GetAll]
 @UsuarioCalidad varchar(200)
AS
SELECT DISTINCT(ADNickName), MAX(IdDestinatario) FROM dbo.Envio_Destinatario WHERE ADNickName IS NOT NULL AND ADNickName <> @UsuarioCalidad AND ADNickName NOT LIKE '%@%' GROUP BY ADNickName ORDER BY 2 DESC