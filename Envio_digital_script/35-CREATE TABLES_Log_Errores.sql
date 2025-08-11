USE [Lumini_DB]
GO

/****** Object:  Table [dbo].[Envio_TipoExcepcion]    Script Date: 12/06/2013 12:38:40 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[Envio_TipoExcepcion](
	[Id] [int] NOT NULL,
	[Descripcion] [varchar](50) NOT NULL,
 CONSTRAINT [PK_Envio_TipoExcepcion] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO


INSERT INTO [dbo].[Envio_TipoExcepcion]
VALUES (0,'Envio_Destinatarios')


SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[Envio_Log_Error](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Fecha] [datetime] NOT NULL,
	[MensajeError] [varchar](max) NOT NULL,
	[StackTrace] [varchar](max) NOT NULL,
	[TipoExcepcion] [int] NOT NULL,
	[Informacion] [varchar](200) NULL,
 CONSTRAINT [PK_Envio_Log_Error] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO

ALTER TABLE [dbo].[Envio_Log_Error]  WITH CHECK ADD  CONSTRAINT [FK_Envio_Log_Error_Envio_TipoExcepcion] FOREIGN KEY([TipoExcepcion])
REFERENCES [dbo].[Envio_TipoExcepcion] ([Id])
GO

ALTER TABLE [dbo].[Envio_Log_Error] CHECK CONSTRAINT [FK_Envio_Log_Error_Envio_TipoExcepcion]
GO
