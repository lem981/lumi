CREATE PROC [dbo].[Envio_GestionDeCambio_Ins_sp] 
    @IdEnvio int,
    @IdSiplac int,
    @Procesada bit, 
    @IdBloqueSiplac int, 
    @Fecha datetime, 
    @TipoGC int
    
AS 
	INSERT INTO [dbo].[Envio_GestionDeCambio] ([IdEnvio], [IdSiplac], [Procesada], IdBloqueSiplac, Fecha, TipoGC )
	SELECT @IdEnvio, @IdSiplac, @Procesada, @IdBloqueSiplac, @Fecha, @TipoGC
	
	SELECT SCOPE_IDENTITY()
