CREATE TABLE [dbo].[Envio] (
    [IdEnvio]             INT            IDENTITY (1, 1) NOT NULL,
    [FechaCreacion]       DATETIME       NOT NULL,
    [Materia]             VARCHAR (200)  NOT NULL,
    [Modulo]              VARCHAR (200)  NOT NULL,
    [Edicion]             VARCHAR (200)  NOT NULL,
    [Programa]            VARCHAR (200)  NOT NULL,
    [IdEstado]            INT            NOT NULL,
    [FechaEstado]         DATETIME       NOT NULL,
    [LineaPrograma]       VARCHAR (200)  NULL,
    [TipoPrograma]        VARCHAR (200)  NULL,
    [IdLineaPrograma]     INT            NULL,
    [IdTipoPrograma]      INT            NULL,
    [IdPrograma]          INT            NULL,
    [IdModulo]            INT            NULL,
    [IdMateria]           INT            NULL,
    [MotivoUltimoRechazo] VARCHAR (8000) NULL,
    [UsuarioCreacion]     VARCHAR (200)  NULL,
    [UsuarioSecretaria]   VARCHAR (200)  NULL,
    [LinkFrontEnd]        VARCHAR (200)  NULL,
    [UsuarioModificacion] VARCHAR (200)  NULL,
    [VersionCarpeta]      INT            NULL,
    [CampusVirtual]       BIT            CONSTRAINT [campusvirtual_F] DEFAULT ('0') NULL,
    [LinkOneDrive]        VARCHAR (500)  NULL,
    [UnicoModulo]         BIT            NULL,
    [UrlAulaVirtual]      NVARCHAR (200) NULL,
    [PasswordAulaVirtual] NVARCHAR(200) NULL, 
    CONSTRAINT [Envio_PK] PRIMARY KEY CLUSTERED ([IdEnvio] ASC)
);



