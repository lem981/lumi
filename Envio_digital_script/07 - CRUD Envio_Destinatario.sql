if not exists(select * from sys.columns where Name = N'IdSiebel' and Object_ID = Object_ID(N'Envio_Destinatario'))
begin
   alter table Envio_Destinatario add IdSiebel varchar(50)  NULL
end

GO

ALTER TABLE [dbo].[Envio_Permiso] DROP CONSTRAINT Envio_Destinatario_Envio_Permiso_FK1

ALTER TABLE [dbo].[Envio_Permiso] ADD CONSTRAINT [Envio_Destinatario_Envio_Permiso_FK1] FOREIGN KEY (
	 [IdEnvio]
	, [TipoDocumento]
	, [Documento]
	)
	REFERENCES [dbo].[Envio_Destinatario] (
	[IdEnvio]
	, [TipoDocumento]
	, [Documento]
	)
   ON UPDATE CASCADE
   ON DELETE CASCADE

GO

EXEC BorrarProcedure '[Envio_Destinatario_Get_sp]'
GO
CREATE PROC [dbo].[Envio_Destinatario_Get_sp] 
    @TipoDocumento VARCHAR(10),
    @Documento VARCHAR(20),
    @IdEnvio INT
AS 
	SELECT [TipoDocumento], [Documento], [IdEnvio], [E-mail], [Apellido], [Nombre], [SegundoNombre], [Activo], EsOrigenCRM, Enviado, ADNickName, IdSiebel 
	FROM   [dbo].[Envio_Destinatario] 
	WHERE  ([TipoDocumento] = @TipoDocumento OR @TipoDocumento IS NULL) 
	       AND ([Documento] = @Documento OR @Documento IS NULL) 
	       AND ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
GO

EXEC BorrarProcedure '[Envio_Destinatario_Ins_sp]'
GO
CREATE PROC [dbo].[Envio_Destinatario_Ins_sp] 
    @TipoDocumento varchar(10),
    @Documento varchar(20),
    @IdEnvio int,
    @Email varchar(100),
    @Apellido varchar(100),
    @Nombre varchar(100),
    @SegundoNombre varchar(100),
    @Activo bit,
	@EsOrigenCRM bit,
	@Enviado bit,
	@ADNickName varchar(200),
	@IdSiebel varchar(50)
AS
	INSERT INTO [dbo].[Envio_Destinatario] ([TipoDocumento], [Documento], [IdEnvio], [E-mail], [Apellido], [Nombre], [SegundoNombre], [Activo], EsOrigenCRM, Enviado, ADNickName, IdSiebel)
	SELECT @TipoDocumento, @Documento, @IdEnvio, @Email, @Apellido, @Nombre, @SegundoNombre, @Activo, @EsOrigenCRM, @Enviado, @ADNickName, @IdSiebel
GO

EXEC BorrarProcedure '[Envio_Destinatario_Upd_sp]'
GO
CREATE PROC [dbo].[Envio_Destinatario_Upd_sp] 
    @TipoDocumento varchar(10),
    @Documento varchar(20),
    @IdEnvio int,
    @Email varchar(100),
    @Apellido varchar(100),
    @Nombre varchar(100),
    @SegundoNombre varchar(100),
    @Activo bit,
	@EsOrigenCRM bit,
	@Enviado bit,
	@ADNickName varchar(200),
	@IdSiebel varchar(50)
AS 
	IF (@IdSiebel IS NULL)
	BEGIN
	 UPDATE [dbo].[Envio_Destinatario]
	SET    [TipoDocumento] = @TipoDocumento, [Documento] = @Documento, [IdEnvio] = @IdEnvio, [E-mail] = @Email, [Apellido] = @Apellido, 
			[Nombre] = @Nombre, [SegundoNombre] = @SegundoNombre, [Activo] = @Activo, EsOrigenCRM = @EsOrigenCRM, Enviado = @Enviado, ADNickName = @ADNickName
	  WHERE TipoDocumento=@TipoDocumento AND Documento=@Documento     
	AND [IdEnvio] = @IdEnvio
	 
	 	END
	ELSE  
		BEGIN     
	 UPDATE [dbo].[Envio_Destinatario]
	SET    [TipoDocumento] = @TipoDocumento, [Documento] = @Documento, [IdEnvio] = @IdEnvio, [E-mail] = @Email, [Apellido] = @Apellido, 
			[Nombre] = @Nombre, [SegundoNombre] = @SegundoNombre, [Activo] = @Activo, EsOrigenCRM = @EsOrigenCRM, Enviado = @Enviado, ADNickName = @ADNickName
	 WHERE  IdSiebel = @IdSiebel
	 AND [IdEnvio] = @IdEnvio
 
	END
GO

EXEC BorrarProcedure '[Envio_Destinatario_Del_sp]'
GO
CREATE PROC [dbo].[Envio_Destinatario_Del_sp] 
    @TipoDocumento varchar(10),
    @Documento varchar(20),
    @IdEnvio int
AS 
	DELETE
	FROM   [dbo].[Envio_Destinatario]
	WHERE  [TipoDocumento] = @TipoDocumento
	       AND [Documento] = @Documento
	       AND [IdEnvio] = @IdEnvio
GO

EXEC BorrarProcedure '[TipoDocumentoByNombre_Get_sp]'
GO
CREATE PROCEDURE [dbo].[TipoDocumentoByNombre_Get_sp] 
@Nombre varchar(50)
AS 
	SELECT  Id FROM    TipoDocumento WHERE   AcronimoActiveDirectory = @Nombre