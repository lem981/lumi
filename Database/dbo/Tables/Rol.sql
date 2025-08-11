CREATE TABLE [dbo].[Rol] (
    [Rol_ID]     INT          IDENTITY (1, 1) NOT NULL,
    [Rol_Nombre] VARCHAR (50) NOT NULL,
    [TS]         ROWVERSION   NOT NULL,
    CONSTRAINT [PK_Rol] PRIMARY KEY CLUSTERED ([Rol_ID] ASC),
    CONSTRAINT [IX_Rol] UNIQUE NONCLUSTERED ([Rol_Nombre] ASC)
);

