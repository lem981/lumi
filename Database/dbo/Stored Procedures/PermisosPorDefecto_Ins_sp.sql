
CREATE PROC [dbo].[PermisosPorDefecto_Ins_sp] 
    @IdEnvio int,
    @Apertutas int,
    @AperturasSinLimite bit,
    @Impresiones int,
    @ImpresionesSinLimite bit,
    @FechaCaducidad datetime,
    @CopiaLocal bit,
    @MarcaDeAgua bit
AS 
	INSERT INTO [dbo].[PermisosPorDefecto] ([IdEnvio], [Apertutas], [AperturasSinLimite], [Impresiones], [ImpresionesSinLimite], [FechaCaducidad], [CopiaLocal], [MarcaDeAgua])
	SELECT @IdEnvio, @Apertutas, @AperturasSinLimite, @Impresiones, @ImpresionesSinLimite, @FechaCaducidad, @CopiaLocal, @MarcaDeAgua
