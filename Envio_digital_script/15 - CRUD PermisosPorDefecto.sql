
CREATE PROC [dbo].[Envio_PermisosPorDefecto_Get_sp] 
    @IdEnvio INT,
AS 
	SELECT [IdEnvio], [aperturas], [AperturasSinLimite], [Impresiones], [ImpresionesSinLimite], [FechaCaducidad], [CopiaLocal], [MarcaDeAgua] 
	FROM   [dbo].[Envio_PermisosPorDefecto] 
	WHERE  ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 

GO

CREATE PROC [dbo].[Envio_PermisosPorDefecto_Ins_sp] 
    @IdEnvio int,
    @aperturas int,
    @AperturasSinLimite bit,
    @Impresiones int,
    @ImpresionesSinLimite bit,
    @FechaCaducidad datetime,
    @CopiaLocal bit,
    @MarcaDeAgua bit
AS 
	INSERT INTO [dbo].[Envio_PermisosPorDefecto] ([IdEnvio], [aperturas], [AperturasSinLimite], [Impresiones], [ImpresionesSinLimite], [FechaCaducidad], [CopiaLocal], [MarcaDeAgua])
	SELECT @IdEnvio, @aperturas, @AperturasSinLimite, @Impresiones, @ImpresionesSinLimite, @FechaCaducidad, @CopiaLocal, @MarcaDeAgua
GO

CREATE PROC [dbo].[Envio_PermisosPorDefecto_Upd_sp] 
    @IdEnvio int,
    @aperturas int,
    @AperturasSinLimite bit,
    @Impresiones int,
    @ImpresionesSinLimite bit,
    @FechaCaducidad datetime,
    @CopiaLocal bit,
    @MarcaDeAgua bit
AS 
	UPDATE [dbo].[Envio_PermisosPorDefecto]
	SET    [IdEnvio] = @IdEnvio, [aperturas] = @aperturas, [AperturasSinLimite] = @AperturasSinLimite, [Impresiones] = @Impresiones, [ImpresionesSinLimite] = @ImpresionesSinLimite, [FechaCaducidad] = @FechaCaducidad, [CopiaLocal] = @CopiaLocal, [MarcaDeAgua] = @MarcaDeAgua
	WHERE  [IdEnvio] = @IdEnvio
	       
GO

CREATE PROC [dbo].[Envio_PermisosPorDefecto_Del_sp] 
    @IdEnvio int
AS 
	DELETE
	FROM   [dbo].[Envio_PermisosPorDefecto]
	WHERE  [IdEnvio] = @IdEnvio

GO
