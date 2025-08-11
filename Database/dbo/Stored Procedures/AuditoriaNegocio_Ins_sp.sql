CREATE PROCEDURE [dbo].[AuditoriaNegocio_Ins_sp]
@IdObjeto int ,
@IdDatoNegocio int ,
@Propiedad varchar (max),
@Estado varchar (50),
@Fecha datetime ,
@UsuarioNT varchar (100),
@UsuarioNombre varchar (200),
@ValorAnterior nvarchar (max),
@ValorNuevo nvarchar (max)
AS
insert into AuditoriaNegocio
(
	Id_Objeto,
	Id_DatoNegocio,
	Propiedad,
	Estado,
	Fecha,
	UsuarioNT,
	UsuarioNombre,
	ValorAnterior,
	ValorNuevo
)
values
(
	@IdObjeto,
	@IdDatoNegocio,
	@Propiedad,
	@Estado,
	@Fecha,
	@UsuarioNT,
	@UsuarioNombre,
	@ValorAnterior,
	@ValorNuevo
)
