EXEC sp_rename '[Envio_Log_Error].[Informacion]', 'Mail', 'COLUMN'

ALTER TABLE dbo.Envio_Log_Error ADD TipoDocumento varchar(50), Documento varchar(50), ADNickName varchar(50), IdEnvio int, Programa varchar(250),Modulo varchar(100)

