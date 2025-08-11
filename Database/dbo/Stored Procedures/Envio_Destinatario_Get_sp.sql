
/* el alcance decía permitir NULL, pero solo a los efectos de que no sean inconsistentes
 * los registros cargados, ya que luego se actualizarían todos a 0. Pero poniendo DEFAULT=0 y no 
 * permitiendo NULL se consigue el mismo efecto en un solo paso */
/*ALTER TABLE Envio_Destinatario ADD Excluido BIT NOT NULL DEFAULT 0
GO
*/

CREATE PROC [dbo].[Envio_Destinatario_Get_sp] 
    @IdDestinatario INT,
    @IdEnvio INT
AS 
	SELECT [TipoDocumento], [Documento], [IdEnvio], [E-mail], [Apellido], [Nombre], [SegundoNombre], [Activo], EsOrigenCRM, Enviado, ADNickName, IdSiebel, IdDestinatario , [Password], [Excluido],[Equipo]
	FROM   [dbo].[Envio_Destinatario] 
	WHERE  (IdDestinatario = @IdDestinatario OR @IdDestinatario IS NULL) 
	       AND ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 

