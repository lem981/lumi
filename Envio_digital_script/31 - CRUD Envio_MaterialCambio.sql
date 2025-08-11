CREATE TABLE [dbo].[Envio_MaterialCambio]
(
[IdMaterialCambio] [int] NOT NULL IDENTITY(1, 1),
[IdGestionDeCambio] [int] NOT NULL,
[IdSiplac] [int] NOT NULL,
[IdMaterial] [int] NOT NULL,
[IdActividad] [int] NOT NULL,
[IdBloque] [int] NOT NULL,
[IdEnvio] [int] NOT NULL,
[AdjuntoOriginal] [varchar] (200) COLLATE Latin1_General_CI_AI NULL,
[LinkSingleClick] [varchar] (500) COLLATE Latin1_General_CI_AI NULL,
[Titulo] [varchar] (150) COLLATE Latin1_General_CI_AI NULL,
[Agregado] [bit] NULL,
[Eliminado] [bit] NULL,
[FechaCreacion] [datetime] NULL
)
GO
	
	
ALTER TABLE [dbo].[Envio_MaterialCambio] ADD CONSTRAINT [Envio_MaterialCambio_PK] PRIMARY KEY CLUSTERED (
	[IdMaterialCambio]
)

GO

CREATE PROC [dbo].[Envio_MaterialCambio_Ins_sp] 
    @IdGestionDeCambio int,
    @IdSiplac int,
    @IdMaterial int,
    @IdActividad int,
    @IdBloque int,
    @IdEnvio int,
    @AdjuntoOriginal varchar(200),
    @LinkSingleClick varchar(500),
    @Titulo varchar(150),
    @Agregado bit,
    @Eliminado bit,
    @FechaCreacion datetime
AS 
	INSERT INTO [dbo].[Envio_MaterialCambio] ([IdGestionDeCambio], [IdSiplac], [IdMaterial], [IdActividad], [IdBloque], [IdEnvio], [AdjuntoOriginal], [LinkSingleClick], [Titulo], [Agregado], [Eliminado], [FechaCreacion])
	SELECT @IdGestionDeCambio, @IdSiplac, @IdMaterial, @IdActividad, @IdBloque, @IdEnvio, @AdjuntoOriginal, @LinkSingleClick, @Titulo, @Agregado, @Eliminado, @FechaCreacion
GO