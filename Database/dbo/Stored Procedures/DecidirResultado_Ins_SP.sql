
CREATE PROCEDURE dbo.DecidirResultado_Ins_SP
@Moneda					VARCHAR(50),
@ValidacionDomicilio	VARCHAR(100),
@FechaHora				DATETIME,
@CodAutorizacion		VARCHAR(100),
@Cuotas					INT,
@ValidaFechaNac			VARCHAR(50),
@ValidaNroDoc			VARCHAR(50),
@Titular				VARCHAR(MAX),
@Monto					DECIMAL(18,4),
@EmailComprador			VARCHAR(MAX),
@ValidaNroPuerta		VARCHAR(50),
@ValidaTipoDoc			VARCHAR(50),
@NroOperacion			INT,
@Resultado				VARCHAR(100),
@Tarjeta				VARCHAR(50)
AS
INSERT INTO DecidirResultado
(
Moneda,
ValidacionDomicilio,
FechaHora,
CodAutorizacion,
Cuotas,
ValidaFechaNac,
ValidaNroDoc,
Titular,
Monto,
EmailComprador,
ValidaNroPuerta,
ValidaTipoDoc,
NroOperacion,
Resultado,
Tarjeta
)
VALUES
(
@Moneda,
@ValidacionDomicilio,
@FechaHora,
@CodAutorizacion,
@Cuotas,
@ValidaFechaNac,
@ValidaNroDoc,
@Titular,
@Monto,
@EmailComprador,
@ValidaNroPuerta,
@ValidaTipoDoc,
@NroOperacion,
@Resultado,
@Tarjeta
)
