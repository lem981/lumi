EXEC BorrarProcedure 'Envio_Actividad_Get_sp'
GO

CREATE PROC [dbo].[Envio_Actividad_Get_sp] 
    @IdActividad INT,
    @IdBloque INT,
    @IdEnvio INT   
AS 
	DECLARE @FechaEnviado DATETIME
	SET @FechaEnviado = (SELECT el.Fecha FROM dbo.Envio e inner join dbo.Envio_Estado_Log el on e.IdEnvio=el.IdEnvio where el.IdEstadoNuevo=7 and e.IdEnvio=@IdEnvio)
	SELECT [IdActividad], [IdBloque], [IdEnvio], IdSiplac, Horario, Titulo,
	CAST(CASE WHEN FechaAlta >= ISNULL(@FechaEnviado,GETDATE()) AND DATEADD(mm, 1, FechaAlta)>GETDATE() THEN 1 ELSE 0 END AS BIT) 'EsNueva' ,FechaAlta
	FROM   [dbo].[Envio_Actividad] 
	WHERE  ([IdActividad] = @IdActividad OR @IdActividad IS NULL) 
	       AND ([IdBloque] = @IdBloque OR @IdBloque IS NULL) 
	       AND ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
	ORDER BY Horario
	
GO

EXEC BorrarProcedure 'Envio_Actividad_Ins_sp'
GO

CREATE PROC [dbo].[Envio_Actividad_Ins_sp] 
    @IdActividad int,
    @IdBloque int,
    @IdEnvio int,
	@IdSiplac int,
    @Horario varchar(20),
    @Titulo varchar(255),
    @FechaAlta datetime
AS 
	INSERT INTO [dbo].[Envio_Actividad] ([IdBloque], [IdEnvio], IdSiplac, Horario, Titulo, FechaAlta)
	SELECT @IdBloque, @IdEnvio, @IdSiplac, @Horario, @Titulo , @FechaAlta
	
	SELECT SCOPE_IDENTITY()
	
GO

EXEC BorrarProcedure 'Envio_Actividad_Upd_sp'
GO
CREATE PROC [dbo].[Envio_Actividad_Upd_sp] 
    @IdActividad int,
    @IdBloque int,
    @IdEnvio int,
	@IdSiplac int,
    @Horario varchar(20),
    @Titulo varchar(255)
AS 
	UPDATE [dbo].[Envio_Actividad]
	SET    [IdBloque] = @IdBloque, [IdEnvio] = @IdEnvio, [IdSiplac] = @IdSiplac, [Horario] = @Horario, [Titulo] = @Titulo, FechaAlta= GETDATE()
	WHERE  [IdActividad] = @IdActividad
	       AND [IdBloque] = @IdBloque
	       AND [IdEnvio] = @IdEnvio	

GO

EXEC BorrarProcedure 'Envio_Destinatario_GC_Notificacion_Get_sp'
GO

CREATE  PROC [dbo].[Envio_Destinatario_GC_Notificacion_Get_sp] 
    @Id INT
AS 
	SELECT dn.Id, dn.TipoDocumento,dn.Documento, dn.IdEnvio, Enviado, dn.email, dn.FechaAlta, dn.FechaEnvio , e.Programa, dn.BodyMail
	FROM   [dbo].[Envio_Destinatario_GC_Notificacion] dn left join Envio e on dn.IdEnvio = e.IdEnvio
	WHERE  ([Id] = @Id OR @Id IS NULL)
	AND Enviado = 0 

GO

EXEC BorrarProcedure 'Envio_Destinatario_GC_Notificacion_Ins_sp'
GO
CREATE PROC [dbo].[Envio_Destinatario_GC_Notificacion_Ins_sp] 
	@TipoDocumento VARCHAR(10),
    @Documento VARCHAR(20),
    @IdEnvio int,
    @Enviado bit,
    @email varchar(200),
    @FechaAlta datetime,
    @FechaEnvio datetime,
    @BodyMail varchar(max)
AS 
	INSERT INTO [dbo].[Envio_Destinatario_GC_Notificacion] ([TipoDocumento],[Documento], [IdEnvio], [Enviado], [email], [FechaAlta], [FechaEnvio],[BodyMail])
	SELECT @TipoDocumento, @Documento, @IdEnvio, @Enviado, @email, @FechaAlta, @FechaEnvio, @BodyMail

GO

EXEC BorrarProcedure 'Envio_MaterialCambio_GetFromGestionDeCambio_sp'
GO
CREATE PROC [dbo].[Envio_MaterialCambio_GetFromGestionDeCambio_sp] 
	@IdGestionDeCambio int
AS 
	SELECT [IdMaterialCambio], [IdGestionDeCambio], [IdEnvio],[IdSiplac],[IdMaterial],[IdBloque],[IdActividad],[AdjuntoOriginal],[LinkSingleClick],[Titulo],[Agregado],[Eliminado],[FechaCreacion]
	FROM   [dbo].[Envio_MaterialCambio] 
	WHERE  ([IdGestionDeCambio] = @IdGestionDeCambio ) 
	
GO

EXEC BorrarProcedure 'Envio_ModificacionBloque_Get_sp'
GO

CREATE PROC [dbo].[Envio_ModificacionBloque_Get_sp] 
    @TipoCambio INT,
    @IdBloque INT,
    @IdSiplac INT,
    @IdEnvio INT	
AS 
	SELECT IdCambio,TipoCambio,IdBloque, IdSiplac, IdEnvio, Fecha
	FROM   [dbo].[Envio_ModificacionBloque]  
	WHERE  (IdEnvio = @IdEnvio OR @IdEnvio IS NULL) 
	       AND (IdSiplac = @IdSiplac OR @IdSiplac IS NULL) 
	       AND (IdBloque = @IdBloque OR @IdBloque IS NULL) 
	       AND (TipoCambio = @TipoCambio OR @TipoCambio IS NULL)
	       AND DATEADD(mm,1,Fecha)>=GETDATE() 

GO  

EXEC BorrarProcedure 'Envio_ModificacionBloque_Ins_sp'
GO

CREATE PROC [dbo].[Envio_ModificacionBloque_Ins_sp] 
    @TipoCambio int,
    @IdBloque int,
    @IdSiplac int,
    @IdEnvio int
AS 
	INSERT INTO [dbo].[Envio_ModificacionBloque] ([TipoCambio], [IdBloque], [IdSiplac], [IdEnvio],[Fecha] )
	SELECT @TipoCambio, @IdBloque, @IdSiplac, @IdEnvio, GETDATE()
	
	SELECT SCOPE_IDENTITY()  
	
GO

EXEC BorrarProcedure 'Envio_Profesor_Get_sp'
GO
CREATE PROC [dbo].[Envio_Profesor_Get_sp] 
    @IdEnvio INT,
    @IdActividad INT,
    @IdBloque INT,
    @IdProfesor INT	
AS 
	DECLARE @FechaEnviado DATETIME
	SET @FechaEnviado = (SELECT el.Fecha FROM dbo.Envio e inner join dbo.Envio_Estado_Log el on e.IdEnvio=el.IdEnvio where el.IdEstadoNuevo=7 and e.IdEnvio=@IdEnvio)
	SELECT IdEnvio, IdActividad, IdBloque, IdProfesor, IdSiplac, Apellido, Nombre, Titulo,
	CAST(CASE WHEN FechaAlta >= ISNULL(@FechaEnviado,GETDATE()) AND DATEADD(mm, 1, FechaAlta)>GETDATE() THEN 1 ELSE 0 END AS BIT) 'EsNuevo', Documento, TipoDocumento, ADNickName,FechaAlta
	FROM   [dbo].[Envio_Profesor]  
	WHERE  (IdEnvio = @IdEnvio OR @IdEnvio IS NULL) 
	       AND (IdActividad = @IdActividad OR @IdActividad IS NULL) 
	       AND (IdBloque = @IdBloque OR @IdBloque IS NULL) 
	       AND (IdProfesor = @IdProfesor OR @IdProfesor IS NULL)   
	       
GO

EXEC BorrarProcedure 'Envio_Profesor_Ins_sp'
GO

CREATE PROC [dbo].[Envio_Profesor_Ins_sp] 
    @IdEnvio int,
    @IdActividad int,
    @IdBloque int,
    @IdSiplac int,
    @Apellido varchar(100),
    @Nombre varchar(100),
    @Titulo varchar(200),
    @FechaAlta datetime,
    @Documento varchar(50),
    @TipoDocumento varchar(50),
    @ADNickName varchar(100)
AS 
	INSERT INTO [dbo].[Envio_Profesor] ([IdEnvio], [IdActividad], [IdBloque], [IdSiplac], [Apellido], [Nombre], [Titulo], [FechaAlta], [Documento], [TipoDocumento], [ADNickName] )
	SELECT @IdEnvio, @IdActividad, @IdBloque, @IdSiplac, @Apellido, @Nombre, @Titulo,@FechaAlta, @Documento, @TipoDocumento, @ADNickName 
	
	SELECT SCOPE_IDENTITY()

GO

EXEC BorrarProcedure 'Envio_Profesor_Upd_sp'
GO

CREATE PROC [dbo].[Envio_Profesor_Upd_sp] 
    @IdEnvio int,
    @IdActividad int,
    @IdBloque int,
    @IdProfesor int,
    @IdSiplac int,
    @Apellido varchar(100),
    @Nombre varchar(100),
    @Titulo varchar(200),
    @FechaAlta datetime,
    @Documento varchar(50),
    @TipoDocumento varchar(50),
    @ADNickName varchar(100)
AS 

BEGIN
	UPDATE [dbo].[Envio_Profesor]
	SET    [IdEnvio] = @IdEnvio, [IdActividad] = @IdActividad, [IdBloque] = @IdBloque, [IdSiplac] = @IdSiplac, [Apellido] = @Apellido, [Nombre] = @Nombre, [Titulo] = @Titulo,[FechaAlta]=@FechaAlta, [Documento]=@Documento, [TipoDocumento]=@TipoDocumento, [ADNickName]= @ADNickName
	WHERE  [IdEnvio] = @IdEnvio
	       AND [IdActividad] = @IdActividad
	       AND [IdBloque] = @IdBloque
	       AND [IdProfesor] = @IdProfesor
END 

GO


EXEC BorrarProcedure 'Envio_BloqueFrontEnd_Get_sp'
GO

CREATE PROC [dbo].[Envio_BloqueFrontEnd_Get_sp] 
	@IdPrograma int,
	@IdModulo int,
	@IdMateria int,
	@FechaIni datetime,
	@FechaFin datetime,
	@IdBloque int
AS 
	SELECT Envio.IdEnvio,Envio.VersionCarpeta, Envio_Bloque.IdBloque, [Titulo], Envio_Bloque.Materia, [Fecha], Turno, 
		   Envio_Bloque.Aula, Envio_Bloque.Horario, CAST( COUNT(DISTINCT IdMaterial) AS INT ) CantidadMateriales,  
		   CAST( isnull(Envio_Bloque.Peso,0) AS INT ) PesoTotal,
		   CAST((	SELECT isnull((SELECT top 1 1 FROM envio_materialCambio em 
					inner join Envio_Estado_log ee on em.idEnvio = ee.Idenvio
					WHERE  DATEADD(mm, 1, em.FechaCreacion)  > getdate() -- la fecha de la gestion de cambio + 30 dias >dia de hoy
					and    em.FechaCreacion > ee.Fecha   -- la fecha de la gestion de cambio > fecha en la que se paso el envío a estado enviado
					and envio_bloque.IdBloque = em.IdBloque
					and ee.IdEstadoNuevo=7), 0 ) ) AS BIT )  'GestionDeCambioPendiente',
					
			CAST((	SELECT isnull((SELECT top 1 1 FROM Envio_GestionDeCambio gdc 
					inner join Envio_Estado_log ee on gdc.idEnvio = ee.Idenvio
					WHERE  DATEADD(mm, 1, gdc.Fecha)  > getdate() -- la fecha de la gestion de cambio + 30 dias >dia de hoy
					and    gdc.Fecha > ee.Fecha   -- la fecha de la gestion de cambio > fecha en la que se paso el envío a estado enviado
					and gdc.Procesada=1
					and envio_bloque.IdSiplac = gdc.IdBloqueSiplac 
					and ee.IdEstadoNuevo=7), 0 ) ) AS BIT )  'GestionDeCambioBloquePendiente',
							
			isnull(( SELECT stuff((SELECT  '|'+ Titulo  
				FROM  envio_materialCambio em 
					inner join Envio_Estado_log ee on em.idEnvio = ee.Idenvio
					WHERE DATEADD(mm, 1, getdate()) < em.FechaCreacion
					and ee.Fecha > em.FechaCreacion
					and envio_bloque.IdBloque = em.IdBloque
					and em.eliminado = 1
				FOR XML PATH('')), 1,1, '') ), '') 'MaterialesEliminados'
		  
	FROM   [dbo].[Envio_Bloque] 
			INNER JOIN Envio ON  [Envio_Bloque].IdEnvio = Envio.IdEnvio
			LEFT JOIN Envio_Material  ON  Envio_Material.IdBloque = Envio_Bloque.IdBloque AND Envio_Material.EnCarpeta=1
	WHERE  Envio.IdPrograma = @IdPrograma
	AND  Envio.IdModulo = @IdModulo
	AND (Envio.IdMateria = @IdMateria OR @IdMateria IS NULL)
	AND (convert(varchar,Envio_Bloque.Fecha , 111) >=  convert(varchar,@FechaIni , 111) OR @FechaIni  IS NULL)
	AND (convert(varchar,Envio_Bloque.Fecha , 111) <=  convert(varchar,@FechaFin , 111) OR @FechaFin  IS NULL)
	AND (Envio_Bloque.IdBloque = @IdBloque  OR @IdBloque  IS NULL)
	AND envio.IdEstado in (2,3,4,7,8,9,10) -- -- estado enviado,aprobación solicitada y pre aprobacion solicitada
	GROUP BY Envio.IdEnvio, Envio_Bloque.IdBloque, [Titulo], Envio_Bloque.Materia, [Fecha], Turno, Envio_Bloque.Aula, Envio_Bloque.Horario,Envio_Bloque.Peso,Envio_bloque.IdSiplac, Envio.VersionCarpeta
	ORDER BY Fecha asc
	
GO
