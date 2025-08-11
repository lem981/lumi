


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
	@IdSiebel varchar(50),
	@IdDestinatario INT,
	@Password varchar(200),
	@Excluido bit,
	@Equipo varchar(100)
AS 
   
	 UPDATE [dbo].[Envio_Destinatario]
	SET    [TipoDocumento] = @TipoDocumento, [Documento] = @Documento, [IdEnvio] = @IdEnvio, [E-mail] = @Email, [Apellido] = @Apellido, 
			[Nombre] = @Nombre, [SegundoNombre] = @SegundoNombre, [Activo] = @Activo, EsOrigenCRM = @EsOrigenCRM, Enviado = @Enviado, ADNickName = @ADNickName, [Password] = @Password, IdSiebel = @IdSiebel, [Excluido] = @Excluido,[Equipo] = @Equipo
	 WHERE IdDestinatario = @IdDestinatario    
	 AND [IdEnvio] = @IdEnvio
