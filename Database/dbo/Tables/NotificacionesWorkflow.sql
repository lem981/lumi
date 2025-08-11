CREATE TABLE [dbo].[NotificacionesWorkflow] (
    [IdMaterial]             INT          NOT NULL,
    [FechaNotificacion]      DATETIME     NOT NULL,
    [Estado]                 VARCHAR (50) NOT NULL,
    [TipoNotificacion]       VARCHAR (50) NOT NULL,
    [Enviado_Autor]          INT          NOT NULL,
    [Enviado_Vinculo_Siplac] INT          NOT NULL
);

