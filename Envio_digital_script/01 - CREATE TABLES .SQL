
	CREATE TABLE [dbo].[Envio_Permiso] (
	 [IdBloque] INTEGER  NOT NULL  
	, [IdActividad] INTEGER  NOT NULL  
	, [IdEnvio] INTEGER  NOT NULL 
	, [TipoDocumento] VARCHAR(10)  NOT NULL 
	, [Documento] VARCHAR(20)  NOT NULL  
	, [IdMaterial] INTEGER  NOT NULL  
	, [Aperturas] INTEGER  NULL  
	, [Impresiones] INTEGER  NULL  
	, [ImpresionesSinLimite] BIT  NULL  
	, [AperturasSinLimite] BIT  NULL  
	, [CopiaLocal] BIT  NOT NULL  
	, [FechaCaducidad] DATETIME  NOT NULL  
	, [MarcaDeAgua] BIT  NOT NULL  
	)
	GO

	CREATE TABLE [dbo].[Envio_PermisosPorDefecto]
(
[IdEnvio] [int] NOT NULL,
[Aperturas] [int] NOT NULL,
[AperturasSinLimite] [bit] NOT NULL,
[Impresiones] [int] NOT NULL,
[ImpresionesSinLimite] [bit] NOT NULL,
[FechaCaducidad] [datetime] NULL,
[CopiaLocal] [bit] NOT NULL,
[MarcaDeAgua] [bit] NOT NULL
)
GO

	CREATE TABLE [dbo].[Envio]
(
[IdEnvio] [int] NOT NULL IDENTITY(1, 1),
[FechaCreacion] [datetime] NOT NULL,
[Materia] [varchar] (200) COLLATE Latin1_General_CI_AI NOT NULL,
[Modulo] [varchar] (200) COLLATE Latin1_General_CI_AI NOT NULL,
[Edicion] [varchar] (200) COLLATE Latin1_General_CI_AI NOT NULL,
[Programa] [varchar] (200) COLLATE Latin1_General_CI_AI NOT NULL,
[IdEstado] [int] NOT NULL,
[FechaEstado] [datetime] NOT NULL,
[LineaPrograma] [varchar] (200) COLLATE Latin1_General_CI_AI NULL,
[TipoPrograma] [varchar] (200) COLLATE Latin1_General_CI_AI NULL,
[IdLineaPrograma] [int] NULL,
[IdTipoPrograma] [int] NULL,
[IdPrograma] [int] NULL,
[IdModulo] [int] NULL,
[IdMateria] [int] NULL,
[MotivoUltimoRechazo] [varchar] (8000) COLLATE Latin1_General_CI_AI NULL,
[UsuarioCreacion] [varchar] (200) COLLATE Latin1_General_CI_AI NULL,
[UsuarioSecretaria] [varchar] (200) COLLATE Latin1_General_CI_AI NULL,
[LinkFrontEnd] [varchar] (200) COLLATE Latin1_General_CI_AI NULL,
[UsuarioModificacion] [varchar] (200) COLLATE Latin1_General_CI_AI NULL
)
GO


CREATE TABLE [dbo].[Envio_Destinatario]
(
[TipoDocumento] [varchar] (10) COLLATE Latin1_General_CI_AI NOT NULL,
[Documento] [varchar] (20) COLLATE Latin1_General_CI_AI NOT NULL,
[IdEnvio] [int] NOT NULL,
[E-mail] [varchar] (100) COLLATE Latin1_General_CI_AI NOT NULL,
[Apellido] [varchar] (100) COLLATE Latin1_General_CI_AI NOT NULL,
[Nombre] [varchar] (100) COLLATE Latin1_General_CI_AI NOT NULL,
[SegundoNombre] [varchar] (100) COLLATE Latin1_General_CI_AI NULL,
[Activo] [bit] NOT NULL,
[EsOrigenCRM] [bit] NULL,
[Enviado] [bit] NULL,
[ADNickName] [varchar] (200) COLLATE Latin1_General_CI_AI NULL
)
GO

	CREATE TABLE [dbo].[AD_Aprobador] (
	[IdAprobador] INTEGER IDENTITY NOT NULL  
	, [Apellido] VARCHAR(200)  NULL  
	, [Nombre] VARCHAR(200)  NULL  
	, [E-mail] VARCHAR(200)  NULL  
	)
	GO



	CREATE TABLE [dbo].[Envio_Log] (
	  [NombreUsuario] VARCHAR(50)  NOT NULL  
	, [IdEnvio] INTEGER  NOT NULL  
	, [FechaAprobacion] DATETIME  NOT NULL  
	)
	GO

	CREATE TABLE [dbo].[LUMINI_Material_Academico] (
	  [IdMaterial] INTEGER  NOT NULL  
	)
	GO

	CREATE TABLE [dbo].[Envio_Bloque] (
	[IdBloque]  INTEGER IDENTITY NOT NULL  
	, [IdEnvio] INTEGER  NOT NULL 
	, [Terminado] BIT  NOT NULL  
	, [Titulo] VARCHAR(255)  NOT NULL  
	, [Materia] VARCHAR(255)  NULL  
	, [Area] VARCHAR(255)  NULL  
	, [Turno] INTEGER  NULL  
	, [Fecha] DATETIME  NULL  
	, [IdSiplac] INTEGER NULL
	)
	GO

	CREATE TABLE [dbo].[Envio_Actividad] (
	[IdActividad] INTEGER IDENTITY NOT NULL  
	, [IdBloque] INTEGER  NOT NULL  
	, [IdEnvio] INTEGER  NOT NULL  
	, [IdSiplac] INTEGER NULL
	)
	GO
	
	CREATE TABLE [dbo].[Envio_Material_Adjunto]
(
[IdMaterial] [int] NOT NULL IDENTITY(1, 1),
[IdActividad] [int] NOT NULL,
[IdBloque] [int] NOT NULL,
[IdEnvio] [int] NOT NULL,
[NombreAdjunto] [varchar] (200) COLLATE Latin1_General_CI_AI NULL,
[ReferenciaAlDocumento] [varchar] (200) COLLATE Latin1_General_CI_AI NULL,
[LinkSingleClick] [varchar] (500) COLLATE Latin1_General_CI_AI NULL,
[Enviado] [bit] NULL,
[IdSiplac] [int] NOT NULL,
[AdjuntoOriginal] [varchar] (200) COLLATE Latin1_General_CI_AI NULL,
[Comentario] [varchar] (200) COLLATE Latin1_General_CI_AI NULL
)
GO

	CREATE TABLE [dbo].[Envio_Material] (
	[IdMaterial] [int] IDENTITY(1,1) NOT NULL,
	[IdActividad] [int] NOT NULL,
	[IdBloque] [int] NOT NULL,
	[IdEnvio] [int] NOT NULL,
	[NombreAdjunto] [varchar](200) NULL,
	[ReferenciaAlDocumento] [varchar](500) NULL,
	[Aperturas] [int] NULL,
	[AperturasSinLimite] [bit] NULL,
	[Impresiones] [int] NULL,
	[ImpresionesSinLimite] [bit] NULL,
	[CopiaLocal] [bit] NULL,
	[FechaCaducidad] [datetime] NULL,
	[MarcaDeAgua] [bit] NULL,
	[Enviado] [bit] NULL,
	[EnCarpeta] [bit] NULL,
	[IdSiplac] [int] NOT NULL,
	[AdjuntoOriginal] [varchar](200) NULL,
	[LinkSingleClick] VARCHAR(500)  NULL, 
	[Comentario] [varchar](200) NULL,
	[Peso] [bigint] NULL
	)
	GO

	CREATE TABLE [dbo].[Envio_Estado] (
	[IdEstado] INTEGER NOT NULL  
	, [Nombre] VARCHAR(50)  NOT NULL  
	)
	GO

	CREATE TABLE [dbo].[Envio_Material_Extracurricular] (
	[IdEnvio] INTEGER NOT NULL  
	, [ReferenciaAlDocumento] varchar(200)  NOT NULL  
	, [Nombre] VARCHAR(100)  NOT NULL  
	)
	GO

	CREATE TABLE [dbo].[Envio_Profesor] (
	[IdEnvio] INTEGER NOT NULL 
	,[IdActividad] INTEGER NOT NULL  
	, [IdBloque] INTEGER  NOT NULL  
	, [IdProfesor] INTEGER identity NOT NULL
	, [IdSiplac] INTEGER NULL
	, [Apellido] VARCHAR(100)   NULL  
	, [Nombre] VARCHAR(100)   NULL 
	)
	GO
	
	
	CREATE TABLE [dbo].[Envio_Aprobador_Notificacion](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[IdAprobador] int NOT NULL,
		[IdEnvio] int NOT NULL,
		[Enviado] [bit] NULL,
		[email] [varchar](200) NOT NULL,
		[FechaAlta] [datetime] NOT NULL,
		[FechaEnvio] [datetime] NULL
	)
	GO
	
	CREATE TABLE [dbo].[Envio_GestionDeCambio] (
	  [IdGestionDeCambio]  INTEGER IDENTITY NOT NULL  
	, [IdEnvio] INTEGER  NOT NULL 
	, [IdSiplac] INTEGER NULL
	, [Procesada] BIT  NOT NULL  
	)
	GO
	
	CREATE TABLE [dbo].[Envio_Destinatario_Notificacion](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[TipoDocumento] VARCHAR(10)  NOT NULL, 
		[Documento] VARCHAR(20)  NOT NULL,
		[IdEnvio] int NOT NULL,
		[Enviado] [bit] NULL,
		[email] [varchar](200) NOT NULL,
		[FechaAlta] [datetime] NOT NULL,
		[FechaEnvio] [datetime] NULL
	)
	GO
	
	CREATE TABLE [dbo].[Envio_MotivoRechazo](
		[IdMotivo] [int] IDENTITY(1,1) NOT NULL,
		[Descripcion] VARCHAR(500) NULL, 
	)
	GO
	
	CREATE TABLE [dbo].[Envio_Estado_Log] (
		 [IdEstadoLog] INTEGER IDENTITY NOT NULL 
		,[IdEnvio] INTEGER NOT NULL	 
		,[IdEstadoNuevo] INTEGER NOT NULL  
		,[IdEstadoViejo] INTEGER NOT NULL  
		,[Usuario] VARCHAR(200) NOT NULL  
		,[Fecha] DATETIME NOT NULL  
		)
	GO

	CREATE TABLE [dbo].[Envio_Secretaria_Notificacion](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[NombreAD] VARCHAR(100) NOT NULL,
		[IdEnvio] int NOT NULL,
		[Comentario] VARCHAR(500) NULL,
		[Enviado] [bit] NULL,
		[email] [varchar](200) NOT NULL,
		[FechaAlta] [datetime] NOT NULL,
		[FechaEnvio] [datetime] NULL
	)
	GO
 
	