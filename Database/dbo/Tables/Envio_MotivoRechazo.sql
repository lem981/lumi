CREATE TABLE [dbo].[Envio_MotivoRechazo] (
    [IdMotivo]    INT           IDENTITY (1, 1) NOT NULL,
    [Descripcion] VARCHAR (500) NULL,
    CONSTRAINT [Envio_Envio_MotivoRechazo_PK] PRIMARY KEY CLUSTERED ([IdMotivo] ASC)
);

