USE [Lumini_DB]
GO

/****** Object:  Table [dbo].[Envio_Log_Descargas]    Script Date: 12/22/2014 12:18:04 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[Envio_Log_Descargas](
	[IdPrograma] [int] NULL,
	[IdModulo] [int] NULL,
	[FechaPrograma] [datetime] NULL,
	[IdBloque] [int] NULL,
	[IdMaterial] [varchar](100) NULL,
	[FechaDescarga] [datetime] NULL,
	[Usuario] [varchar](100) NULL,
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO


