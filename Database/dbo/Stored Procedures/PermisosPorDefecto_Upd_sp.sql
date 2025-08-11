
CREATE PROC [dbo].[PermisosPorDefecto_Upd_sp] 
    @IdEnvio int,
    @ID int,
    @Apertutas int,
    @AperturasSinLimite bit,
    @Impresiones int,
    @ImpresionesSinLimite bit,
    @FechaCaducidad datetime,
    @CopiaLocal bit,
    @MarcaDeAgua bit
AS 
	UPDATE [dbo].[PermisosPorDefecto]
	SET    [IdEnvio] = @IdEnvio, [Apertutas] = @Apertutas, [AperturasSinLimite] = @AperturasSinLimite, [Impresiones] = @Impresiones, [ImpresionesSinLimite] = @ImpresionesSinLimite, [FechaCaducidad] = @FechaCaducidad, [CopiaLocal] = @CopiaLocal, [MarcaDeAgua] = @MarcaDeAgua
	WHERE  [IdEnvio] = @IdEnvio
	       AND [ID] = @ID
