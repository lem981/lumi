CREATE TABLE [dbo].[Envio_Destinatario] (
    [TipoDocumento]  VARCHAR (10)  NOT NULL,
    [Documento]      VARCHAR (20)  NOT NULL,
    [IdEnvio]        INT           NOT NULL,
    [E-mail]         VARCHAR (100) NOT NULL,
    [Apellido]       VARCHAR (100) NOT NULL,
    [Nombre]         VARCHAR (100) NOT NULL,
    [SegundoNombre]  VARCHAR (100) NULL,
    [Activo]         BIT           NOT NULL,
    [EsOrigenCRM]    BIT           NULL,
    [Enviado]        BIT           NULL,
    [ADNickName]     VARCHAR (200) NULL,
    [IdSiebel]       VARCHAR (50)  NULL,
    [IdDestinatario] INT           IDENTITY (1, 1) NOT NULL,
    [Password]       VARCHAR (200) NULL,
    [Excluido]       BIT           CONSTRAINT [DF_Envio_Destinatario_Excluido] DEFAULT ((0)) NOT NULL,
    [Equipo] VARCHAR(100) NULL, 
    CONSTRAINT [PK_Envio_Destinatario] PRIMARY KEY CLUSTERED ([IdDestinatario] ASC),
    CONSTRAINT [Envios_Destinatarios] FOREIGN KEY ([IdEnvio]) REFERENCES [dbo].[Envio] ([IdEnvio]) ON DELETE CASCADE ON UPDATE CASCADE
);

