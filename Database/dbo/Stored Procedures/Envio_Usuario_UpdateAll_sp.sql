CREATE PROCEDURE [dbo].[Envio_Usuario_UpdateAll_sp] 
	@NuevoADNickNameConDominio  varchar(200),
	@AntiguoADNickNameSinDominio varchar(200)
AS

BEGIN
	UPDATE [Envio_Usuario] SET ADNickName = @NuevoADNickNameConDominio WHERE ADNickName = @AntiguoADNickNameSinDominio

END