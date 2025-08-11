
CREATE PROCEDURE dbo.Persona_Upd_sp
        @iId INT ,
        @sCUIL CHAR(13) ,
        @vsPrimerNombre VARCHAR(20) ,
        @vsSegundoNombre VARCHAR(20) ,
        @vsApellidos VARCHAR(50) ,
        @Id_TipoDocumento INT ,
        @Documento VARCHAR(50) ,
        @Procedencia VARCHAR(100) ,
        @vsEmail VARCHAR(100) ,
        @bSincronismoOk BIT ,
        @vsUsuarioNT VARCHAR(100) ,
        @bis_Academico BIT ,
        @FechaNacimiento DATETIME ,
        @Sexo INT ,
        @id_Pais INT,
        @id_dear INT
AS 
        UPDATE  Persona
        SET     CUIL = @sCUIL ,
                PrimerNombre = @vsPrimerNombre ,
                SegundoNombre = @vsSegundoNombre ,
                Apellidos = @vsApellidos ,
                Id_TipoDocumento = @Id_TipoDocumento ,
                Documento = @Documento ,
                Procedencia = @Procedencia ,
                Email = @vsEmail ,
                SincronismoOk = @bSincronismoOk ,
                UsuarioNT = @vsUsuarioNT ,
                is_Academico = @bis_Academico ,
                FechaNacimiento = @FechaNacimiento ,
                Sexo = @sexo ,
                id_Pais = @id_pais,
                id_Dear = @id_Dear
        WHERE   Id = @iId
