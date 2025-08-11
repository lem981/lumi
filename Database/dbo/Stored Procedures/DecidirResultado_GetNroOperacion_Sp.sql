

CREATE PROCEDURE dbo.DecidirResultado_GetNroOperacion_Sp
@nroOperacion int 
AS
SELECT * FROM DecidirResultado
WHERE NroOperacion = @nroOperacion

