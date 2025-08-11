CREATE TABLE [dbo].[CantidadEmpleados] (
    [Id]          INT          IDENTITY (1, 1) NOT NULL,
    [Descripcion] VARCHAR (50) NOT NULL,
    [ts]          ROWVERSION   NOT NULL,
    CONSTRAINT [PK_CantidadEmpleados] PRIMARY KEY CLUSTERED ([Id] ASC)
);

