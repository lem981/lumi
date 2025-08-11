CREATE TABLE [dbo].[DocumentosBK] (
    [id_MaterialAcademico] INT             NOT NULL,
    [fecha_BK]             DATETIME        NOT NULL,
    [documentoWord]        VARBINARY (MAX) NOT NULL,
    [documentoPDF]         VARBINARY (MAX) NULL
);

