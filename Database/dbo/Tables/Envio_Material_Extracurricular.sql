CREATE TABLE [dbo].[Envio_Material_Extracurricular] (
    [IdEnvio]               INT           NOT NULL,
    [ReferenciaAlDocumento] VARCHAR (200) NOT NULL,
    [Nombre]                VARCHAR (100) NOT NULL,
    CONSTRAINT [Envio_Material_Extracurricular_PK] PRIMARY KEY CLUSTERED ([IdEnvio] ASC),
    CONSTRAINT [Envio_Envio_Material_Extracurricular_FK1] FOREIGN KEY ([IdEnvio]) REFERENCES [dbo].[Envio] ([IdEnvio])
);

