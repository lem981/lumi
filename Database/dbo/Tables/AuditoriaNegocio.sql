CREATE TABLE [dbo].[AuditoriaNegocio] (
    [Id]             INT            IDENTITY (1, 1) NOT NULL,
    [Id_Objeto]      INT            NOT NULL,
    [Id_DatoNegocio] INT            NOT NULL,
    [Propiedad]      VARCHAR (MAX)  NOT NULL,
    [Estado]         VARCHAR (50)   NULL,
    [Fecha]          DATETIME       NOT NULL,
    [UsuarioNT]      VARCHAR (100)  NOT NULL,
    [UsuarioNombre]  VARCHAR (200)  NOT NULL,
    [ValorAnterior]  NVARCHAR (MAX) NULL,
    [ValorNuevo]     NVARCHAR (MAX) NULL
);

