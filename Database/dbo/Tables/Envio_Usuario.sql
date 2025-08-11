CREATE TABLE [dbo].[Envio_Usuario] (
    [UsuarioID]            INT           IDENTITY (1, 1) NOT NULL,
    [ADNickName]           VARCHAR (200) NOT NULL,
    [Password]             VARCHAR (200) NULL,
    [CredencialesEnviadas] BIT           NOT NULL,
    CONSTRAINT [PK_Envio_Usuario] PRIMARY KEY CLUSTERED ([UsuarioID] ASC)
);

