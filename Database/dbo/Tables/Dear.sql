CREATE TABLE [dbo].[Dear] (
    [id]                   INT           IDENTITY (1, 1) NOT NULL,
    [DescripcionEspanol]   VARCHAR (200) NOT NULL,
    [DescripcionIngles]    VARCHAR (200) NOT NULL,
    [DescripcionPortugues] VARCHAR (200) CONSTRAINT [DF_Dear_DescripcionPortugues] DEFAULT ('') NOT NULL,
    CONSTRAINT [PK__Dear__50C5FA01] PRIMARY KEY CLUSTERED ([id] ASC)
);

