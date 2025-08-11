CREATE PROCEDURE [dbo].[AuditoriaNegocio_Upd_sp]
@iId int ,
@iId_Objeto int ,
@iId_DatoNegocio int ,
@vsPropiedad varchar (max),
@vsEstado varchar (50),
@dtFecha datetime ,
@vsUsuarioNT varchar (100),
@vsUsuarioNombre varchar (200),
@nvsValorAnterior nvarchar (max),
@nvsValorNuevo nvarchar (max)

AS


update AuditoriaNegocio
set
	Id_Objeto = @iId_Objeto,
	Id_DatoNegocio = @iId_DatoNegocio,
	Propiedad = @vsPropiedad,
	Estado = @vsEstado,
	Fecha = @dtFecha,
	UsuarioNT = @vsUsuarioNT,
	UsuarioNombre = @vsUsuarioNombre,
	ValorAnterior = @nvsValorAnterior,
	ValorNuevo = @nvsValorNuevo
where
	Id = @iId
