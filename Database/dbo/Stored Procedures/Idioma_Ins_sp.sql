CREATE PROCEDURE [dbo].[Idioma_Ins_sp]
        @vsDescripcionCorta VARCHAR(2) ,
        @vsDescripcion VARCHAR(50)
AS 
        INSERT  INTO Idioma
                ( DescripcionCorta ,
                  Descripcion
                )
        VALUES  (
                  @vsDescripcionCorta ,
                  @vsDescripcion
                )
