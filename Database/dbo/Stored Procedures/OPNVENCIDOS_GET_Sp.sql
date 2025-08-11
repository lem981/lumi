
create  PROCEDURE [dbo].[OPNVENCIDOS_GET_Sp]
AS
select IDDRM from dbo.DRM_validacion where FechaLiminite < getdate()