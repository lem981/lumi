CREATE PROC [dbo].[Envio_Permiso_Get_sp] 
	@TipoDocumento VARCHAR(10),
    @Documento VARCHAR(20),
    @IdEnvio INT,
	@IdBloque INT,
    @IdActividad INT,
    @IdMaterial INT
AS 
	SELECT [IdBloque], [IdActividad], [IdEnvio], [TipoDocumento], [Documento], [IdMaterial], [Aperturas], [Impresiones], [ImpresionesSinLimite], [AperturasSinLimite], [CopiaLocal], [FechaCaducidad], [MarcaDeAgua] 
	FROM   [dbo].[Envio_Permiso] 
	WHERE  ([IdBloque] = @IdBloque OR @IdBloque IS NULL) 
	       AND ([IdActividad] = @IdActividad OR @IdActividad IS NULL) 
	       AND ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
	       AND ([TipoDocumento] = @TipoDocumento OR @TipoDocumento IS NULL) 
	       AND ([Documento] = @Documento OR @Documento IS NULL) 
	       AND ([IdMaterial] = @IdMaterial OR @IdMaterial IS NULL) 
GO

CREATE PROC [dbo].[Envio_Permiso_Ins_sp] 
    @IdBloque int,
    @IdActividad int,
    @IdEnvio int,
    @TipoDocumento varchar(10),
    @Documento varchar(20),
    @IdMaterial int,
    @Aperturas int,
    @Impresiones int,
    @ImpresionesSinLimite bit,
    @AperturasSinLimite bit,
    @CopiaLocal bit,
    @FechaCaducidad datetime,
    @MarcaDeAgua bit
AS 
	INSERT INTO [dbo].[Envio_Permiso] ([IdBloque], [IdActividad], [IdEnvio], [TipoDocumento], [Documento], [IdMaterial], [Aperturas], [Impresiones], [ImpresionesSinLimite], [AperturasSinLimite], [CopiaLocal], [FechaCaducidad], [MarcaDeAgua])
	SELECT @IdBloque, @IdActividad, @IdEnvio, @TipoDocumento, @Documento, @IdMaterial, @Aperturas, @Impresiones, @ImpresionesSinLimite, @AperturasSinLimite, @CopiaLocal, @FechaCaducidad, @MarcaDeAgua
GO

CREATE PROC [dbo].[Envio_Permiso_Upd_sp] 
    @IdBloque int,
    @IdActividad int,
    @IdEnvio int,
    @TipoDocumento varchar(10),
    @Documento varchar(20),
    @IdMaterial int,
    @Aperturas int,
    @Impresiones int,
    @ImpresionesSinLimite bit,
    @AperturasSinLimite bit,
    @CopiaLocal bit,
    @FechaCaducidad datetime,
    @MarcaDeAgua bit
AS 
	UPDATE [dbo].[Envio_Permiso]
	SET    [IdBloque] = @IdBloque, [IdActividad] = @IdActividad, [IdEnvio] = @IdEnvio, [TipoDocumento] = @TipoDocumento, [Documento] = @Documento, [IdMaterial] = @IdMaterial, [Aperturas] = @Aperturas, [Impresiones] = @Impresiones, [ImpresionesSinLimite] = @ImpresionesSinLimite, [AperturasSinLimite] = @AperturasSinLimite, [CopiaLocal] = @CopiaLocal, [FechaCaducidad] = @FechaCaducidad, [MarcaDeAgua] = @MarcaDeAgua
	WHERE  [IdBloque] = @IdBloque
	       AND [IdActividad] = @IdActividad
	       AND [IdEnvio] = @IdEnvio
	       AND [TipoDocumento] = @TipoDocumento
	       AND [Documento] = @Documento
	       AND [IdMaterial] = @IdMaterial
GO
CREATE PROC [dbo].[Envio_Permiso_Del_sp] 
    @IdBloque int,
    @IdActividad int,
    @IdEnvio int,
    @TipoDocumento varchar(10),
    @Documento varchar(20),
    @IdMaterial int
AS 
	DELETE
	FROM   [dbo].[Envio_Permiso]
	WHERE  [IdBloque] = @IdBloque
	       AND [IdActividad] = @IdActividad
	       AND [IdEnvio] = @IdEnvio
	       AND [TipoDocumento] = @TipoDocumento
	       AND [Documento] = @Documento
	       AND [IdMaterial] = @IdMaterial
GO
