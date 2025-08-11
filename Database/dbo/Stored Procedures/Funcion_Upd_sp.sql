CREATE PROCEDURE [dbo].[Funcion_Upd_sp]
        @iFuncion_ID INT ,
        @vsFuncion_Nombre VARCHAR(50) ,
        @vsFuncion_Referencia VARCHAR(50) ,
        @iFuncion_Padre_ID INT ,
        @bFuncion_EsMenu BIT ,
        @siFuncion_Nivel_Menu SMALLINT ,
        @tspTS TIMESTAMP
AS 
        UPDATE  Funcion
        SET     Funcion_Nombre = @vsFuncion_Nombre ,
                Funcion_Referencia = @vsFuncion_Referencia ,
                Funcion_Padre_ID = @iFuncion_Padre_ID ,
                Funcion_EsMenu = @bFuncion_EsMenu ,
                Funcion_Nivel_Menu = @siFuncion_Nivel_Menu
        WHERE   Funcion_ID = @iFuncion_ID
