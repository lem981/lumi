SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Envio_ModificacionBloque](
	[IdCambio] [int] IDENTITY(1,1) NOT NULL,
	[TipoCambio] [int] NOT NULL,
	[IdBloque] [int] NOT NULL,
	[IdSiplac] [int] NOT NULL,
	[IdEnvio] [int] NOT NULL,
	[Fecha] [datetime] NULL,
 CONSTRAINT [PK_Envio_ModificacionBloque] PRIMARY KEY CLUSTERED 
(
	[IdCambio] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO


ALTER TABLE [dbo].[Envio_Destinatario_GC_Notificacion]  ADD BodyMail varchar(max)

ALTER TABLE [dbo].[Envio_Actividad] ADD [FechaAlta] datetime

ALTER TABLE [dbo].[Envio_Profesor] ADD [FechaAlta] datetime,[Documento] varchar(50) NULL, [TipoDocumento] varchar(50) NULL, [ADNickName] varchar(100) NULL

