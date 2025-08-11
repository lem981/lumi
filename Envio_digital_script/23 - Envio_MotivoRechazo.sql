CREATE  PROC Envio_MotivoRechazo_Get_sp
AS
	SELECT IdMotivo, Descripcion
	FROM Envio_MotivoRechazo	
GO

DELETE Envio_MotivoRechazo

INSERT INTO [Envio_MotivoRechazo]([Descripcion]) VALUES ('Caratula')
GO
INSERT INTO [Envio_MotivoRechazo]([Descripcion]) VALUES ('Carta')
GO
INSERT INTO [Envio_MotivoRechazo]([Descripcion]) VALUES ('Informacion General')
GO
INSERT INTO [Envio_MotivoRechazo]([Descripcion]) VALUES ('Hoja de dirección de programa')
GO
INSERT INTO [Envio_MotivoRechazo]([Descripcion]) VALUES ('CV´s profesores')
GO
INSERT INTO [Envio_MotivoRechazo]([Descripcion]) VALUES ('Horario')
GO
INSERT INTO [Envio_MotivoRechazo]([Descripcion]) VALUES ('Material de estudio, libros, CD')
GO
  