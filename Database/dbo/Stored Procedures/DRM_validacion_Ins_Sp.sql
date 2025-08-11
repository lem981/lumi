
CREATE PROCEDURE [dbo].[DRM_validacion_Ins_Sp]
@IdUsuarioCPGD					INT,
@IdUsuarioPublishing			INT,
@IdMaterialAcademico			INT,
@IdPedidoDetalle				INT,
@FechaLiminite					DATETIME,
@FechaEnvioMail					DATETIME,
@FechaUltimoAccesso				DATETIME,
@IpUltimoAcceso					VARCHAR(50),
@Estado							VARCHAR(100),
@PermiteGrabar					BIT,
@CantidadCopiasPermitidas		INT,
@CantidadAperturasPermitidas	INT,
@CantidadCopiasRealizadas		INT,
@CantidadAperturasRealizadas	INT,
@drmPassword					VARCHAR(50),
@idDRMManual					INT
AS
declare @id uniqueidentifier
set @id = newid()

INSERT INTO DRM_validacion(
IDDRM,
IdUsuarioCPGD,
IdUsuarioPublishing,
IdMaterialAcademico,
IdPedidoDetalle,
FechaLiminite,
FechaEnvioMail,
FechaUltimoAccesso,
IpUltimoAcceso,
Estado,
PermiteGrabar,
CantidadCopiasPermitidas,
CantidadAperturasPermitidas,
CantidadCopiasRealizadas,
CantidadAperturasRealizadas,
DrmPassword,
idDRMManual)
VALUES(@id,
@IdUsuarioCPGD,
@IdUsuarioPublishing,
@IdMaterialAcademico,
@IdPedidoDetalle,
@FechaLiminite,
@FechaEnvioMail,
@FechaUltimoAccesso,
@IpUltimoAcceso,
@Estado,
@PermiteGrabar,
@CantidadCopiasPermitidas,
@CantidadAperturasPermitidas,
@CantidadCopiasRealizadas,
@CantidadAperturasRealizadas,
@drmPassword,
@idDRMManual)

SELECT @id
