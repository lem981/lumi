CREATE PROCEDURE [dbo].[UsuarioPassword_Upd_sp]
	@vcUsuario	VARCHAR(50),
	@vcPasswordActual	VARCHAR(200),
	@vcNuevoPassword	VARCHAR(200),
	@bActualizo		BIT OUTPUT,
	@CantPassAnteriores	INT OUTPUT,
	@bFueraRango		BIT OUTPUT,
	@bBloqueado	 BIT OUTPUT,
	@bActivo	BIT OUTPUT,
	@bExiste bit output
AS

SET @bActualizo=0
SET @bFueraRango=0
SET @bBloqueado=0
SET @bActivo=0
SET @bExiste=0

SELECT 
	@CantPassAnteriores=ParametroSeguridad_HistoriaPasswordAnteriores
FROM
	ParametroSeguridad
WHERE
	ParametroSeguridad_Id=1

DECLARE @iUsuario_ID INT

SELECT
	@iUsuario_ID=Usuario_ID,
	@bBloqueado=Usuario_Bloqueado,
	@bActivo=Usuario_Activo
FROM
	UsuarioIAEPublishing
WHERE
	UPPER(Usuario_Login) = UPPER(@vcUsuario)

IF @bBloqueado=0
BEGIN
	IF @bActivo=1 
	BEGIN
		IF EXISTS(SELECT * FROM UsuarioIAEPublishing WHERE Usuario_ID=@iUsuario_ID  AND Usuario_Password=@vcPasswordActual) 
		BEGIN
			Set @bExiste = 1
			IF (SELECT
					COUNT(*)
				FROM
					ParametroSeguridad
				where
					@vcNuevoPassword IN
						(Select
							HistoriaUsuario_Password
						From
							HistoriaUsuario h1
						Where
							(Select sum(1) From HistoriaUsuario h2 Where h2.HistoriaUsuario_Id > = h1.HistoriaUsuario_Id and Usuario_Id = @iUsuario_ID) < =  @CantPassAnteriores
							And Usuario_Id = @iUsuario_ID
						)
				)=0
			BEGIN
				UPDATE UsuarioIAEPublishing
				SET Usuario_Password=@vcNuevoPassword,Usuario_FechaUltimaModPass=GETDATE()
				WHERE Usuario_ID=@iUsuario_ID 		
				SET @bActualizo=1
		

				INSERT INTO HistoriaUsuario(Usuario_Id,HistoriaUsuario_Password,HistoriaUsuario_FechaCreacion)
				VALUES (@iUsuario_ID,	@vcNuevoPassword,GETDATE())
			END
			ELSE
			BEGIN/*el passwor esta bien pero debe ser diferente a los ultimo xxxx pass*/
				SET @bFueraRango=1			
			END
		END		
		ELSE
		BEGIN
			SET @bActualizo=0
			EXEC SumaIntentoFallido_sp @vcUsuario
		END
	END /*Activo*/
END /*Bloqueado*/
