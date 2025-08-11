CREATE PROCEDURE [dbo].[Encriptaciones_Upd_Estado_Opn_Sp]
@Id INT,
@OpnGenerado INT
AS
UPDATE Encriptaciones SET OpnGenerado = @OpnGenerado, FechaOPN = GETDATE() WHERE Id = @Id
