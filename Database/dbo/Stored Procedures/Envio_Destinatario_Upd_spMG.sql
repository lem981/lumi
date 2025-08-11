CREATE PROCEDURE [dbo].[Envio_Destinatario_Upd_spMG]
	@NuevoADNickNameConDominio  varchar(200),
	@AntiguoADNickNameSinDominio varchar(200)
AS
BEGIN
	UPDATE [Envio_Destinatario] SET ADNickName = @NuevoADNickNameConDominio WHERE ADNickName = @AntiguoADNickNameSinDominio
END