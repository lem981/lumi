CREATE TABLE [dbo].[AreaAcademica] (
    [Id]                   INT          IDENTITY (1, 1) NOT NULL,
    [DescripcionCorta]     VARCHAR (10) NOT NULL,
    [DescripcionInterna]   VARCHAR (50) NOT NULL,
    [DescripcionExterna]   VARCHAR (50) NOT NULL,
    [ts]                   ROWVERSION   NOT NULL,
    [DescripcionExtIngles] VARCHAR (50) NULL,
    CONSTRAINT [PK_AreaAcademica] PRIMARY KEY CLUSTERED ([Id] ASC)
);

