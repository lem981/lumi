USE [Lumini_DB]
GO

/****** Object:  Table [dbo].[Envio_Usuario]    Script Date: 01/09/2014 15:53:48 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[Envio_Usuario](
	[UsuarioID] [int] IDENTITY(1,1) NOT NULL,
	[ADNickName] [varchar](200) NOT NULL,
	[Password] [varchar](200) NULL,
	[CredencialesEnviadas] [bit] NOT NULL,
 CONSTRAINT [PK_Envio_Usuario] PRIMARY KEY CLUSTERED 
(
	[UsuarioID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO


