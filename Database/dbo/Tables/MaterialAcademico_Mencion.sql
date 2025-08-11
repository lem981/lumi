CREATE TABLE [dbo].[MaterialAcademico_Mencion] (
    [Id_MaterialAcademico]     INT           NOT NULL,
    [Id_Persona]               INT           NOT NULL,
    [Id_Mencion]               INT           NOT NULL,
    [Fecha]                    DATETIME      NOT NULL,
    [ContratoFirmadoCheckProf] BIT           NULL,
    [Observaciones]            VARCHAR (200) NULL,
    [ContratoFirmadoCheckPI]   BIT           NULL,
    [Orden]                    INT           NULL,
    [id_Dear]                  INT           NULL,
    CONSTRAINT [PK_MaterialAcademico_Mencion_1] PRIMARY KEY CLUSTERED ([Id_MaterialAcademico] ASC, [Id_Persona] ASC, [Id_Mencion] ASC),
    CONSTRAINT [FK_MaterialAcademico_Mencion_MaterialAcademico] FOREIGN KEY ([Id_MaterialAcademico]) REFERENCES [dbo].[MaterialAcademico] ([Id]),
    CONSTRAINT [FK_MaterialAcademico_Mencion_Mencion] FOREIGN KEY ([Id_Mencion]) REFERENCES [dbo].[Mencion] ([Id])
);

