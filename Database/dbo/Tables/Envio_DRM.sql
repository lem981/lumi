CREATE TABLE [dbo].[Envio_DRM] (
    [IdEnvio]             INT            IDENTITY (1, 1) NOT NULL,
    [FechaCreacion]       DATETIME       NOT NULL,
    [IdEstado]            INT            NOT NULL,
    [FechaEstado]         DATETIME       NOT NULL,
    [MotivoUltimoRechazo] VARCHAR (8000) NULL,
    [UsuarioCreacion]     VARCHAR (200)  NULL,
    [UsuarioSecretaria]   VARCHAR (200)  NULL,
    [LinkFrontEnd]        VARCHAR (200)  NULL,
    [UsuarioModificacion] VARCHAR (200)  NULL,
    [VersionCarpeta]      INT            NULL,
    [CampusVirtual]       BIT            CONSTRAINT [campusvirtuald_F] DEFAULT ('0') NULL,
    [Descripcion]         VARCHAR (200)  NULL,
    [Copias]              INT            NULL,
    [FechaCaducidad]      DATETIME       NULL,
    [PesoZip]             BIGINT         NULL,
    [isPublishing]        BIT            CONSTRAINT [DF__Envio_DRM__isPub__7854C86E] DEFAULT ((0)) NULL,
    CONSTRAINT [EnvioDRM_PK] PRIMARY KEY CLUSTERED ([IdEnvio] ASC)
);

