CREATE TABLE [dbo].[TipoMaterial] (
    [Id]                   INT           IDENTITY (1, 1) NOT NULL,
    [Descripcion]          VARCHAR (100) NOT NULL,
    [DescripcionCorta]     VARCHAR (50)  NOT NULL,
    [CedeDerechos]         INT           NULL,
    [PiePagina]            INT           NULL,
    [ISBN]                 INT           NULL,
    [MaterialProvisorio]   BIT           NOT NULL,
    [Publishing]           BIT           NOT NULL,
    [SIPLAC]               BIT           NOT NULL,
    [ts]                   ROWVERSION    NOT NULL,
    [DescripcionIngles]    VARCHAR (100) NULL,
    [Lumini]               BIT           NOT NULL,
    [DocOblig]             BIT           NULL,
    [ExcluyeNovedad]       BIT           NULL,
    [isGeneroMasculino]    BIT           NULL,
    [DescripcionPortugues] VARCHAR (100) NULL,
    CONSTRAINT [PK_TipoMaterial] PRIMARY KEY CLUSTERED ([Id] ASC)
);

