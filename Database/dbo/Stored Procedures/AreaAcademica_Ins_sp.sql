CREATE PROCEDURE [dbo].[AreaAcademica_Ins_sp]
        @vsDescripcionCorta VARCHAR(10) ,
        @vsDescripcionInterna VARCHAR(50) ,
        @vsDescripcionExterna VARCHAR(50) ,
        @vsDescripcionIngles VARCHAR(50)
AS 
        INSERT  INTO AreaAcademica
                ( DescripcionCorta ,
                  DescripcionInterna ,
                  DescripcionExterna ,
                  DescripcionExtIngles
                )
        VALUES  (
                  @vsDescripcionCorta ,
                  @vsDescripcionInterna ,
                  @vsDescripcionExterna ,
                  @vsDescripcionIngles
                )
