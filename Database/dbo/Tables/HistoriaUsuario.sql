CREATE TABLE [dbo].[HistoriaUsuario] (
    [HistoriaUsuario_Id]            SMALLINT      IDENTITY (1, 1) NOT NULL,
    [Usuario_Id]                    INT           NOT NULL,
    [HistoriaUsuario_Password]      VARCHAR (200) COLLATE SQL_Latin1_General_CP1_CI_AI NULL,
    [HistoriaUsuario_FechaCreacion] DATETIME      NULL,
    CONSTRAINT [PK__HistoriaUsuario__4959E263] PRIMARY KEY NONCLUSTERED ([HistoriaUsuario_Id] ASC),
    CONSTRAINT [FK_HistoriaUsuario_Usuario] FOREIGN KEY ([Usuario_Id]) REFERENCES [dbo].[UsuarioIAEPublishing] ([Usuario_ID])
);

