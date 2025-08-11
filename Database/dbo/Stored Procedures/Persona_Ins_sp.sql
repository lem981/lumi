
CREATE PROCEDURE dbo.Persona_Ins_sp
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
        @id_pais INT,
        @id_dear INT
AS 
        INSERT  INTO Persona
                ( CUIL ,
                  PrimerNombre ,
                  SegundoNombre ,
                  Apellidos ,
                  Id_TipoDocumento ,
                  Documento ,
                  Procedencia ,
                  Email ,
                  SincronismoOk ,
                  UsuarioNT ,
                  is_Academico ,
                  FechaNacimiento ,
                  Sexo ,
                  id_pais,
                  id_dear
                )
        VALUES  (
                  @sCUIL ,
                  @vsPrimerNombre ,
                  @vsSegundoNombre ,
                  @vsApellidos ,
                  @Id_TipoDocumento ,
                  @Documento ,
                  @Procedencia ,
                  @vsEmail ,
                  @bSincronismoOk ,
                  @vsUsuarioNT ,
                  @bis_Academico ,
                  @FechaNacimiento ,
                  @Sexo ,
                  @id_pais,
                  @id_Dear
                )

        SELECT  @@Identity
