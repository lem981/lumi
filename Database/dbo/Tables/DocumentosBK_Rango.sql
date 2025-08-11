CREATE TABLE [dbo].[DocumentosBK_Rango] (
    [id]      INT IDENTITY (1, 1) NOT NULL,
    [idDesde] INT NOT NULL,
    [idHasta] INT NOT NULL,
    CONSTRAINT [PK__DocumentosBK_Ran__7E8CC4B1] PRIMARY KEY CLUSTERED ([id] ASC)
);

