
CREATE PROCEDURE [dbo].[Envio_Usuario_CredencialesEnviadas_sp]
        @ADNickName varchar(200)
AS 
        UPDATE  [dbo].[Envio_Usuario]
        SET     CredencialesEnviadas=1
        WHERE   ADNickName = @ADNickName
