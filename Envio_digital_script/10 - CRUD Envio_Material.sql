
EXEC BorrarProcedure '[Envio_Material_Get_sp]'
GO

CREATE PROC [dbo].[Envio_Material_Get_sp] 
    @IdMaterial INT,
    @IdActividad INT,
    @IdBloque INT,
    @IdEnvio INT
AS 
	SELECT [IdMaterial], [IdActividad], [IdBloque], [IdEnvio], [NombreAdjunto], [ReferenciaAlDocumento], [Aperturas], [AperturasSinLimite], [Impresiones], [ImpresionesSinLimite], [CopiaLocal], [FechaCaducidad], [MarcaDeAgua] , EnCarpeta, Enviado, IdSiplac, LinkSingleClick, Comentario, Peso,
			tm.id 'TipoMaterialId', tm.Descripcion 'TiPoMaterial', o.Descripcion 'origen', AdjuntoOriginal , ma.Codigo, ma.Titulo  --ma.DocumentoNombre 'AdjuntoOriginal'
	FROM   [dbo].[Envio_Material] em	left join MaterialAcademico ma on em.IdSiplac  = ma.Id
										left join TiPoMaterial tm on tm.Id = ma.Id_tipoMaterial
										left join origen o on o.id = ma.Id_origen 	
	WHERE  ([IdMaterial] = @IdMaterial OR @IdMaterial IS NULL) 
	       AND ([IdActividad] = @IdActividad OR @IdActividad IS NULL) 
	       AND ([IdBloque] = @IdBloque OR @IdBloque IS NULL) 
	       AND ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 

GO
										
EXEC BorrarProcedure '[Envio_Material_Ins_sp]'
GO										

CREATE PROC [dbo].[Envio_Material_Ins_sp] 
    @IdMaterial int,
    @IdActividad int,
    @IdBloque int,
    @IdEnvio int,
    @NombreAdjunto varchar(200),
    @ReferenciaAlDocumento varchar(500),
	@Enviado bit,
    @Aperturas int,
    @AperturasSinLimite bit,
    @Impresiones int,
    @ImpresionesSinLimite bit,
    @CopiaLocal bit,
    @FechaCaducidad datetime,
    @MarcaDeAgua bit,
	@EnCarpeta bit,
	@IdSiplac int,
	@AdjuntoOriginal varchar(200),
	@LinkSingleClick varchar(500),
	@Comentario varchar(200),
	@Peso bigint
	
AS 
	INSERT INTO [dbo].[Envio_Material] ([IdActividad], [IdBloque], [IdEnvio], [NombreAdjunto], [ReferenciaAlDocumento],[Enviado], [Aperturas], [AperturasSinLimite], [Impresiones], [ImpresionesSinLimite], [CopiaLocal], [FechaCaducidad], [MarcaDeAgua],
				[EnCarpeta], [IdSiplac],[AdjuntoOriginal], LinkSingleClick, Comentario, Peso)
	SELECT @IdActividad, @IdBloque, @IdEnvio, @NombreAdjunto, @ReferenciaAlDocumento, @Enviado, @Aperturas, @AperturasSinLimite, @Impresiones, @ImpresionesSinLimite, @CopiaLocal, @FechaCaducidad, @MarcaDeAgua, @EnCarpeta,@IdSiplac,@AdjuntoOriginal, @LinkSingleClick, @Comentario, @Peso 

	SELECT SCOPE_IDENTITY()	
GO

EXEC BorrarProcedure '[Envio_Material_Upd_sp]'
GO		

CREATE PROC [dbo].[Envio_Material_Upd_sp] 
    @IdMaterial int,
    @IdActividad int,
    @IdBloque int,
    @IdEnvio int,
    @NombreAdjunto varchar(200),
    @ReferenciaAlDocumento varchar(500),
	@Enviado bit,
    @Aperturas int,
    @AperturasSinLimite bit,
    @Impresiones int,
    @ImpresionesSinLimite bit,
    @CopiaLocal bit,
    @FechaCaducidad datetime,
    @MarcaDeAgua bit,
	@EnCarpeta bit,
	@IdSiplac int,
	@AdjuntoOriginal varchar(200),
	@LinkSingleClick varchar(500),
	@Comentario varchar(200),
	@Peso bigint

AS 
	UPDATE [dbo].[Envio_Material]
	SET    [IdActividad] = @IdActividad, [IdBloque] = @IdBloque, [IdEnvio] = @IdEnvio, [NombreAdjunto] = @NombreAdjunto, [ReferenciaAlDocumento] = @ReferenciaAlDocumento, 
		   [Enviado] = @Enviado, [Aperturas] = @Aperturas, [AperturasSinLimite] = @AperturasSinLimite, [Impresiones] = @Impresiones, [ImpresionesSinLimite] = @ImpresionesSinLimite, 
		   [CopiaLocal] = @CopiaLocal, [FechaCaducidad] = @FechaCaducidad, [MarcaDeAgua] = @MarcaDeAgua, [EnCarpeta] = @EnCarpeta,[IdSiplac] = @IdSiplac,
		   [AdjuntoOriginal]=@AdjuntoOriginal,[LinkSingleClick]=@LinkSingleClick, [Comentario] = @Comentario, Peso = @Peso
	WHERE  [IdMaterial] = @IdMaterial
	       AND [IdActividad] = @IdActividad
	       AND [IdBloque] = @IdBloque
	       AND [IdEnvio] = @IdEnvio
		   
GO

EXEC BorrarProcedure '[Envio_Material_MaterialAcademico_Get_sp]'
GO	

CREATE PROC [dbo].[Envio_Material_MaterialAcademico_Get_sp] 
    @IdSiplac  INT
AS 
	SELECT DocumentoNombre 'AdjuntoOriginal'
	FROM   MaterialAcademico	
	WHERE  Id = @IdSiplac
GO

EXEC BorrarProcedure '[Envio_Material_Del_sp]'
GO	

CREATE PROC [dbo].[Envio_Material_Del_sp] 
    @IdMaterial int
AS 
	DELETE
	FROM   [dbo].[Envio_Permiso]
	WHERE  [IdMaterial] = @IdMaterial


	DELETE
	FROM   [dbo].[Envio_Material]
	WHERE  [IdMaterial] = @IdMaterial
	
GO	

EXEC BorrarProcedure '[Envio_Material_GetAdjunto_sp]'
GO	

CREATE PROC [dbo].[Envio_Material_GetAdjunto_sp] 
    @IdSiplac INT 
AS 
	SELECT [DocumentoPDF]
	FROM   [dbo].[MaterialAcademico]  	
	WHERE  ([Id] = @IdSiplac )  
GO

EXEC BorrarProcedure '[Envio_Material_GetOrigen_sp]'
GO	

CREATE PROC [dbo].[Envio_Material_GetOrigen_sp]
	@IdMaterial INT
AS
SELECT o.Descripcion 'Origen'
FROM [dbo].[MaterialAcademico] ma inner join Origen o on o.Id= ma.Id_Origen
WHERE ma.Id = @IdMaterial
GO