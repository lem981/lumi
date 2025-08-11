
	ALTER TABLE [dbo].[Envio_Permiso] ADD CONSTRAINT [Envio_Permiso_PK] PRIMARY KEY CLUSTERED (
	[IdMaterial]
	, [IdEnvio]
	, [IdBloque]
	, [IdActividad]
	, [Documento]
	, [TipoDocumento]
	)
	GO
	
	ALTER TABLE [dbo].[Envio] ADD CONSTRAINT [Envio_PK] PRIMARY KEY CLUSTERED (
	[IdEnvio]
	)
	GO
	
	ALTER TABLE [dbo].[Envio_Destinatario] ADD CONSTRAINT [Envio_Destinatario_PK] PRIMARY KEY CLUSTERED (
	[IdEnvio]
	, [TipoDocumento]
	, [Documento]
	)
	GO
	
	ALTER TABLE [dbo].[AD_Aprobador] ADD CONSTRAINT [AD_Aprobador_PK] PRIMARY KEY CLUSTERED (
	[IdAprobador]
	)
	GO

	ALTER TABLE [dbo].[Envio_Material_Adjunto] ADD CONSTRAINT [Envio_Material_Adjunto_PK] PRIMARY KEY CLUSTERED (
	[IdMaterial]
	, [IdEnvio]
	, [IdBloque]
	, [IdActividad]
	)
	GO
	
	ALTER TABLE [dbo].[Envio_Log] ADD CONSTRAINT [Envio_Log_PK] PRIMARY KEY CLUSTERED (
	[NombreUsuario]
	, [IdEnvio]
	)
	GO

	ALTER TABLE [dbo].[LUMINI_Material_Academico] ADD CONSTRAINT [LUMINI_Material_Academico_PK] PRIMARY KEY CLUSTERED (
	[IdMaterial]
	)
	GO

	
	ALTER TABLE [dbo].[Envio_Bloque] ADD CONSTRAINT [Envio_Bloque_PK] PRIMARY KEY CLUSTERED (
	[IdBloque]
	, [IdEnvio]
	)
	GO
	
	ALTER TABLE [dbo].[Envio_Profesor] ADD CONSTRAINT [Envio_Profesor_PK] PRIMARY KEY CLUSTERED (
	[IdProfesor]
	, [IdEnvio]
	, [IdBloque]
	, [IdActividad]
	)
	GO

	ALTER TABLE [dbo].[Envio_Actividad] ADD CONSTRAINT [Envio_Actividad_PK] PRIMARY KEY CLUSTERED (
	[IdActividad]
	, [IdBloque]
	, [IdEnvio]
	)
	GO

	ALTER TABLE [dbo].[Envio_Material] ADD CONSTRAINT [Envio_Material_PK] PRIMARY KEY CLUSTERED (
	[IdMaterial]
	, [IdEnvio]
	, [IdBloque]
	, [IdActividad]
	)
	GO

	ALTER TABLE [dbo].[Envio_Estado] ADD CONSTRAINT [Envio_Estado_PK] PRIMARY KEY CLUSTERED (
	[IdEstado]
	)
	GO

	ALTER TABLE [dbo].[Envio_Material_Extracurricular] ADD CONSTRAINT [Envio_Material_Extracurricular_PK] PRIMARY KEY CLUSTERED (
	[IdEnvio]
	)
	GO
	
	ALTER TABLE [dbo].[Envio_Aprobador_Notificacion] ADD CONSTRAINT [Envio_Aprobador_Notificacion_PK] PRIMARY KEY CLUSTERED (
	[Id]
	)
	GO
	
	ALTER TABLE [dbo].[Envio_Destinatario_Notificacion] ADD CONSTRAINT [Envio_Destinatario_Notificacion_PK] PRIMARY KEY CLUSTERED (
	[Id]
	)
	GO
	
	ALTER TABLE [dbo].[Envio_GestionDeCambio] ADD CONSTRAINT [Envio_GestionDeCambio_PK] PRIMARY KEY CLUSTERED (
	[IdGestionDeCambio]
	, [IdEnvio]
	)
	GO
	
	ALTER TABLE [dbo].[Envio_MotivoRechazo] ADD CONSTRAINT [Envio_Envio_MotivoRechazo_PK] PRIMARY KEY CLUSTERED (
	 [IdMotivo]
	)
	GO
	
	ALTER TABLE [dbo].[Envio_Estado_Log] ADD CONSTRAINT [Envio_Estado_Log_PK] PRIMARY KEY CLUSTERED (
		[IdEstadoLog]
	)
	GO
	
	ALTER TABLE [dbo].[Envio_Secretaria_Notificacion] ADD CONSTRAINT [Envio_Secretaria_Notificacion_PK] PRIMARY KEY CLUSTERED (
		[Id]
	)
	GO

	-- Foreign keys

	ALTER TABLE [dbo].[Envio_Permiso] WITH CHECK ADD CONSTRAINT [Envio_Destinatario_Envio_Permiso_FK1] FOREIGN KEY (
	[IdEnvio]
	, [TipoDocumento]
	, [Documento]
	)
	REFERENCES [dbo].[Envio_Destinatario] (
	[IdEnvio]
	, [TipoDocumento]
	, [Documento]
	)
	
	-- no se puede crear foreign keys en 2 tablas al mismo tiempo sobre la tabla envio_permiso!
	--ALTER TABLE [dbo].[Envio_Permiso] WITH CHECK ADD CONSTRAINT [Envio_Material_Adjunto_Envio_Permiso_FK1] FOREIGN KEY (
	--[IdMaterial]
	--, [IdEnvio]
	--, [IdBloque]
	--, [IdActividad]
	--)
	--REFERENCES [dbo].[Envio_Material_Adjunto] (
	--[IdMaterial]
	--, [IdEnvio]
	--, [IdBloque]
	--, [IdActividad]
	--)
	--GO
	ALTER TABLE [dbo].[Envio_Permiso] WITH CHECK ADD CONSTRAINT [Envio_Material_Envio_Permiso_FK1] FOREIGN KEY (
	[IdMaterial]
	, [IdEnvio]
	, [IdBloque]
	, [IdActividad]
	)
	REFERENCES [dbo].[Envio_Material] (
	[IdMaterial]
	, [IdEnvio]
	, [IdBloque]
	, [IdActividad]
	)
	GO

	ALTER TABLE [dbo].[Envio_PermisosPorDefecto] WITH CHECK ADD CONSTRAINT [Envio_Envio_PermisosPorDefecto_FK1] FOREIGN KEY (
	[IdEnvio]
	)
	REFERENCES [dbo].[Envio] (
	[IdEnvio]
	)
	GO

	ALTER TABLE [dbo].[Envio_Destinatario] WITH CHECK ADD CONSTRAINT [Envios_Destinatarios] FOREIGN KEY (
	[IdEnvio]
	)
	REFERENCES [dbo].[Envio] (
	[IdEnvio]
	)
	ON UPDATE CASCADE
	ON DELETE CASCADE
	GO

	ALTER TABLE [dbo].[Envio_Material_Adjunto] WITH CHECK ADD CONSTRAINT [Envio_Actividad_Envio_Material_Adjunto_FK1] FOREIGN KEY (
	[IdActividad]
	, [IdBloque]
	, [IdEnvio]
	)
	REFERENCES [dbo].[Envio_Actividad] (
	[IdActividad]
	, [IdBloque]
	, [IdEnvio]
	)
	GO

	ALTER TABLE [dbo].[Envio_Bloque] WITH CHECK ADD CONSTRAINT [Envio_Envio_Bloque_FK1] FOREIGN KEY (
	[IdEnvio]
	)
	REFERENCES [dbo].[Envio] (
	[IdEnvio]
	)
	GO

	ALTER TABLE [dbo].[Envio_Actividad] WITH CHECK ADD CONSTRAINT [Envio_Bloque_Envio_Actividad_FK1] FOREIGN KEY (
	[IdBloque]
	, [IdEnvio]
	)
	REFERENCES [dbo].[Envio_Bloque] (
	[IdBloque]
	, [IdEnvio]
	)
	GO

	ALTER TABLE [dbo].[Envio_Material] WITH CHECK ADD CONSTRAINT [Envio_Actividad_Envio_Material_FK1] FOREIGN KEY (
	[IdActividad]
	, [IdBloque]
	, [IdEnvio]
	)
	REFERENCES [dbo].[Envio_Actividad] (
	[IdActividad]
	, [IdBloque]
	, [IdEnvio]
	)
	GO

	ALTER TABLE [dbo].[Envio_Material_Extracurricular] WITH CHECK ADD CONSTRAINT [Envio_Envio_Material_Extracurricular_FK1] FOREIGN KEY (
	[IdEnvio]
	)
	REFERENCES [dbo].[Envio] (
	[IdEnvio]
	)
	GO
	
		
	ALTER TABLE [dbo].[Envio_Profesor] WITH CHECK ADD CONSTRAINT [Envio_Actividad_Envio_Profesor_FK1] FOREIGN KEY (
	[IdActividad]
	, [IdBloque]
	, [IdEnvio]
	)
	REFERENCES [dbo].[Envio_Actividad] (
	[IdActividad]
	, [IdBloque]
	, [IdEnvio]
	)
	GO
	
