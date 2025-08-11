if not exists(select * from sys.columns where Name = N'Horario' and Object_ID = Object_ID(N'Envio_Bloque'))
begin
   alter table Envio_Bloque add Horario varchar(20)  NULL
end

if not exists(select * from sys.columns where Name = N'Aula' and Object_ID = Object_ID(N'Envio_Bloque'))
begin
   alter table Envio_Bloque add Aula varchar(50) NULL
end

if not exists(select * from sys.columns where Name = N'Peso' and Object_ID = Object_ID(N'Envio_Bloque'))
begin
   alter table Envio_Bloque add Peso bigint  NULL
end
alter table dbo.Envio_Bloque alter column Aula varchar(100) null


IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID('BorrarProcedure' ) AND type in (N'P', N'PC'))
	DROP PROCEDURE BorrarProcedure
GO	
CREATE PROC [dbo].[BorrarProcedure] 
    @NombreStore varchar(200)
AS 
	DECLARE @sqlCommand varchar(1000)

	IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(@NombreStore ) AND type in (N'P', N'PC'))
	BEGIN
		SET @sqlCommand = 'DROP PROCEDURE ' + @NombreStore 
		EXEC (@sqlCommand)
	END
GO


EXEC BorrarProcedure '[Envio_Bloque_Get_sp]'
GO
CREATE PROC [dbo].[Envio_Bloque_Get_sp] 
    @IdBloque INT,
    @IdEnvio INT
AS 
	SELECT [IdBloque], [IdEnvio], [Terminado], [Titulo], [Materia], [Area], [Turno], [Fecha], IdSiplac,  Aula, Horario, Peso
	FROM   [dbo].[Envio_Bloque] 
	WHERE  ([IdBloque] = @IdBloque OR @IdBloque IS NULL) 
	       AND ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
GO

EXEC BorrarProcedure '[Envio_Bloque_Ins_sp]'
GO
CREATE PROC [dbo].[Envio_Bloque_Ins_sp] 
    @IdBloque int,
    @IdEnvio int,
    @Terminado bit,
    @Titulo varchar(255),
    @Materia varchar(255),
    @Area varchar(255),
    @Turno int,
    @Fecha datetime,
	@IdSiplac int,
	@Aula varchar(100),
	@Horario varchar(20),
	@Peso bigint
AS 
	INSERT INTO [dbo].[Envio_Bloque] ([IdEnvio], [Terminado], [Titulo], [Materia], [Area], [Turno], [Fecha], IdSiplac, Aula, horario, Peso)
	SELECT @IdEnvio, @Terminado, @Titulo, @Materia, @Area, @Turno, @Fecha, @IdSiplac, @Aula, @Horario, @Peso
	
	SELECT SCOPE_IDENTITY()	
GO

EXEC BorrarProcedure '[Envio_Bloque_Upd_sp]'
GO
CREATE PROC [dbo].[Envio_Bloque_Upd_sp] 
    @IdBloque int,
    @IdEnvio int,
    @Terminado bit,
    @Titulo varchar(255),
    @Materia varchar(255),
    @Area varchar(255),
    @Turno int,
    @Fecha datetime,
	@IdSiplac int,
	@Aula varchar(100),
	@Horario varchar(20),
	@Peso bigint
AS 
	UPDATE [dbo].[Envio_Bloque]
	SET    [IdEnvio] = @IdEnvio, [Terminado] = @Terminado, [Titulo] = @Titulo, [Materia] = @Materia, 
	[Area] = @Area, [Turno] = @Turno, [Fecha] = @Fecha, [IdSiplac] = @IdSiplac, Aula = @Aula, Horario = @Horario, Peso = @Peso
	WHERE  [IdBloque] = @IdBloque
	       AND [IdEnvio] = @IdEnvio
GO

EXEC BorrarProcedure '[Envio_Bloque_Del_sp]'
GO
CREATE PROC [dbo].[Envio_Bloque_Del_sp] 
    @IdBloque int
AS 
	DELETE
	FROM   [dbo].[Envio_Bloque]
	WHERE  [IdBloque] = @IdBloque
GO
