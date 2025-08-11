		
CREATE PROCEDURE dbo.Usuario_CPGD_INS_sp
@nombre		VARCHAR(100),
@apellido	VARCHAR(100),
@loggin		VARCHAR(100),
@programa	VARCHAR(100),
@anio		INT,
@email		VARCHAR(500)
AS
INSERT INTO Usuario_CPGD
(nombre,apellido,loggin,programa,anio,email)
VALUES
(@nombre,@apellido,@loggin,@programa,@anio,@email)

SELECT @@IDENTITY
