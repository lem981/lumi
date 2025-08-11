
CREATE PROC [dbo].[Envio_DRM_Log_Error_Ins_sp] 
    @Fecha datetime,
    @MensajeError varchar(max),
    @StackTrace varchar(max),
    @TipoExcepcion int,
    @Mail varchar(200),
    @UserName varchar(50),
    @IdEnvio int
    
AS 
	INSERT INTO [dbo].[Envio_Log_Error] ([Fecha], [MensajeError], [StackTrace],[TipoExcepcion],[Mail],[ADNickName],[IdEnvio])
	SELECT @Fecha, @MensajeError, @StackTrace, @TipoExcepcion, @Mail,@UserName,@IdEnvio

