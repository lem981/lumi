CREATE TABLE [dbo].[Envio_DRM_Usuario] (
    [UsuarioID]            INT           IDENTITY (1, 1) NOT NULL,
    [Email]                VARCHAR (200) NOT NULL,
    [UserName]             VARCHAR (200) NOT NULL,
    [Password]             VARCHAR (200) NULL,
    [CredencialesEnviadas] BIT           NOT NULL,
    [Apellido]             VARCHAR (100) NOT NULL,
    [Nombre]               VARCHAR (100) NOT NULL,
    [SegundoNombre]        VARCHAR (100) NULL,
    CONSTRAINT [PK_Envio_DRM_Usuario] PRIMARY KEY CLUSTERED ([UsuarioID] ASC)
);

