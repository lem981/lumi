CREATE TABLE [dbo].[AD_Aprobador] (
    [IdAprobador] INT           IDENTITY (1, 1) NOT NULL,
    [Apellido]    VARCHAR (200) NULL,
    [Nombre]      VARCHAR (200) NULL,
    [E-mail]      VARCHAR (200) NULL,
    CONSTRAINT [AD_Aprobador_PK] PRIMARY KEY CLUSTERED ([IdAprobador] ASC)
);

