
CREATE PROC [dbo].[Envio_GestionDeCambio_a] 
    @IdEnvio int,
    @IdSiplac int,
    @Procesada bit
AS 
	INSERT INTO [dbo].[Envio_GestionDeCambio] ([IdEnvio], [IdSiplac], [Procesada])
	SELECT @IdEnvio, @IdSiplac, @Procesada
