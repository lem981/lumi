CREATE TABLE [dbo].[Funcion] (
    [Funcion_ID]         INT           NOT NULL,
    [Funcion_Nombre]     VARCHAR (50)  NOT NULL,
    [Funcion_Referencia] VARCHAR (200) NULL,
    [Funcion_Padre_ID]   INT           NULL,
    [Funcion_EsMenu]     BIT           NOT NULL,
    [Funcion_Nivel_Menu] SMALLINT      NULL,
    [Funcion_Orden]      INT           NULL,
    [TS]                 ROWVERSION    NOT NULL,
    [Orden_Jerarquico]   INT           NULL,
    CONSTRAINT [PK_Funcion] PRIMARY KEY CLUSTERED ([Funcion_ID] ASC),
    CONSTRAINT [IX_Funcion] UNIQUE NONCLUSTERED ([Funcion_Nombre] ASC)
);

