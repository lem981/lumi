
CREATE TABLE [dbo].[Envio_PermisosPorDefecto_Programa](
	[IdPrograma] [int] NOT NULL,
	[Aperturas] [int] NOT NULL,
	[AperturasSinLimite] [bit] NOT NULL,
	[Impresiones] [int] NOT NULL,
	[ImpresionesSinLimite] [bit] NOT NULL,
	[FechaCaducidad] [datetime] NOT NULL,
	[CopiaLocal] [bit] NOT NULL,
	[MarcaDeAgua] [bit] NOT NULL,
 CONSTRAINT [PK_Envio_PermisosPorDefecto_Programa_1] PRIMARY KEY CLUSTERED 
(
	[IdPrograma] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO


