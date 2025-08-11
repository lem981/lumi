CREATE TABLE [dbo].[TipoUsuario] (
    [Id]                 INT          IDENTITY (1, 1) NOT NULL,
    [Descripcion]        VARCHAR (50) NOT NULL,
    [TipoUsuarioDefault] BIT          NOT NULL,
    [RequiereAprobacion] BIT          NOT NULL,
    [ExcentoDoNotCopy]   BIT          NOT NULL,
    [IsPrecioDefault]    BIT          NOT NULL,
    CONSTRAINT [PK__TipoUsuario__42ACE4D4] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [Descripcion] UNIQUE NONCLUSTERED ([Descripcion] ASC),
    CONSTRAINT [UNQ_TipoUsuario_Descripcion] UNIQUE NONCLUSTERED ([Descripcion] ASC)
);

