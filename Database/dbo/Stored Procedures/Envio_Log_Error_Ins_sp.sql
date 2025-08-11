
CREATE PROC [dbo].[Envio_Log_Error_Ins_sp] 
    @Fecha datetime,
    @MensajeError varchar(max),
    @StackTrace varchar(max),
    @TipoExcepcion int,
    @Mail varchar(200),
    @TipoDocumento varchar(50),
    @Documento varchar(50),
    @ADNickName varchar(50),
    @IdEnvio int,
    @Programa varchar(250),
    @Modulo varchar(100)
    
AS 
	INSERT INTO [dbo].[Envio_Log_Error] ([Fecha], [MensajeError], [StackTrace],[TipoExcepcion],[Mail],[TipoDocumento],[Documento],[ADNickName],[IdEnvio],[Programa],[Modulo])
	SELECT @Fecha, @MensajeError, @StackTrace, @TipoExcepcion, @Mail,@TipoDocumento,@Documento,@ADNickName,@IdEnvio,@Programa,@Modulo

