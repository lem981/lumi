CREATE TABLE [dbo].[Rol_Funcion] (
    [Rol_Funcion_ID] INT        IDENTITY (1, 1) NOT NULL,
    [Rol_ID]         INT        NOT NULL,
    [Funcion_ID]     INT        NOT NULL,
    [TS]             ROWVERSION NOT NULL,
    CONSTRAINT [PK_Rol_Funcion] PRIMARY KEY CLUSTERED ([Rol_Funcion_ID] ASC),
    CONSTRAINT [FK_Rol_Funcion_Funcion] FOREIGN KEY ([Funcion_ID]) REFERENCES [dbo].[Funcion] ([Funcion_ID]),
    CONSTRAINT [FK_Rol_Funcion_Rol] FOREIGN KEY ([Rol_ID]) REFERENCES [dbo].[Rol] ([Rol_ID]),
    CONSTRAINT [IX_Rol_Funcion] UNIQUE NONCLUSTERED ([Rol_ID] ASC, [Funcion_ID] ASC)
);

