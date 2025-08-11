if not exists(select * from sys.columns where Name = N'Fecha' and Object_ID = Object_ID(N'Envio_GestionDeCambio'))
begin
   alter table Envio_GestionDeCambio add Fecha datetime  NULL
end

if not exists(select * from sys.columns where Name = N'IdBloqueSiplac' and Object_ID = Object_ID(N'Envio_GestionDeCambio'))
begin
   alter table Envio_GestionDeCambio add IdBloqueSiplac int NULL
end

if not exists(select * from sys.columns where Name = N'TipoGC' and Object_ID = Object_ID(N'Envio_GestionDeCambio'))
begin
   alter table Envio_GestionDeCambio add TipoGC int NULL
end


EXEC BorrarProcedure '[Envio_GestionDeCambio_Get_sp]'
GO

CREATE PROC [dbo].[Envio_GestionDeCambio_Get_sp] 
    @IdGestionDeCambio INT,
    @IdEnvio INT
AS 
	SELECT [IdGestionDeCambio], [IdEnvio], [IdSiplac], [Procesada],IdBloqueSiplac, Fecha, TipoGC
	FROM   [dbo].[Envio_GestionDeCambio] 
	WHERE  ([IdGestionDeCambio] = @IdGestionDeCambio OR @IdGestionDeCambio IS NULL) 
	       AND ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
GO


EXEC BorrarProcedure '[Envio_GestionDeCambio_Ins_sp]'
GO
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
GO


EXEC BorrarProcedure '[Envio_GestionDeCambio_Del_sp]'
GO

CREATE PROC [dbo].[Envio_GestionDeCambio_Del_sp] 
    @IdGestionDeCambio int,
    @IdEnvio int
AS 
	DELETE
	FROM   [dbo].[Envio_GestionDeCambio]
	WHERE  [IdGestionDeCambio] = @IdGestionDeCambio
	       AND [IdEnvio] = @IdEnvio
GO
