CREATE TABLE [dbo].[DRM_validacion] (
    [IdDRM]                       UNIQUEIDENTIFIER NOT NULL,
    [IdUsuarioCPGD]               INT              NULL,
    [IdUsuarioPublishing]         INT              NULL,
    [IdMaterialAcademico]         INT              NOT NULL,
    [IdPedidoDetalle]             INT              NULL,
    [FechaLiminite]               DATETIME         NOT NULL,
    [FechaEnvioMail]              DATETIME         NULL,
    [FechaUltimoAccesso]          DATETIME         NULL,
    [IpUltimoAcceso]              VARCHAR (50)     NOT NULL,
    [Estado]                      VARCHAR (100)    NOT NULL,
    [PermiteGrabar]               BIT              NOT NULL,
    [CantidadCopiasPermitidas]    INT              NOT NULL,
    [CantidadAperturasPermitidas] INT              NOT NULL,
    [CantidadCopiasRealizadas]    INT              NOT NULL,
    [CantidadAperturasRealizadas] INT              NOT NULL,
    [DrmPassword]                 VARCHAR (50)     NOT NULL,
    [IdDRMManual]                 INT              NULL,
    CONSTRAINT [PK__DRM_validacion__29AC2CE0] PRIMARY KEY CLUSTERED ([IdDRM] ASC)
);

