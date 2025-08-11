CREATE TABLE [dbo].[TipoMaterial_ListaPrecio] (
    [id]              INT   IDENTITY (1, 1) NOT NULL,
    [Id_TipoMaterial] INT   NOT NULL,
    [Id_TipoUsuario]  INT   NOT NULL,
    [PrecioUSD]       MONEY NOT NULL,
    CONSTRAINT [PK__TipoMaterial_Lis__52E34C9D] PRIMARY KEY CLUSTERED ([id] ASC),
    CONSTRAINT [FK_TIPOMAT_LP_TIPOMATERIAL] FOREIGN KEY ([Id_TipoMaterial]) REFERENCES [dbo].[TipoMaterial] ([Id]),
    CONSTRAINT [FK_TIPOMAT_LP_TIPOUSUARIO] FOREIGN KEY ([Id_TipoUsuario]) REFERENCES [dbo].[TipoUsuario] ([Id])
);

