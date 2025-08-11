CREATE PROCEDURE [dbo].[Funcion_Ins_sp]
        @iFuncion_ID INT ,
        @vsFuncion_Nombre VARCHAR(50) ,
        @vsFuncion_Referencia VARCHAR(50) ,
        @iFuncion_Padre_ID INT ,
        @bFuncion_EsMenu BIT ,
        @siFuncion_Nivel_Menu SMALLINT
AS 
        INSERT  INTO Funcion
                ( Funcion_ID ,
                  Funcion_Nombre ,
                  Funcion_Referencia ,
                  Funcion_Padre_ID ,
                  Funcion_EsMenu ,
                  Funcion_Nivel_Menu
                )
        VALUES  (
                  @iFuncion_ID ,
                  @vsFuncion_Nombre ,
                  @vsFuncion_Referencia ,
                  @iFuncion_Padre_ID ,
                  @bFuncion_EsMenu ,
                  @siFuncion_Nivel_Menu
                )
