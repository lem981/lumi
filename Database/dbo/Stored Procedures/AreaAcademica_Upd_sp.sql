CREATE PROCEDURE [dbo].[AreaAcademica_Upd_sp]
        @iId INT ,
        @vsDescripcionCorta VARCHAR(10) ,
        @vsDescripcionInterna VARCHAR(50) ,
        @vsDescripcionExterna VARCHAR(50) ,
        @tspts TIMESTAMP ,
        @vsDescripcionIngles VARCHAR(50)
AS 
        UPDATE  AreaAcademica
        SET     DescripcionCorta = @vsDescripcionCorta ,
                DescripcionInterna = @vsDescripcionInterna ,
                DescripcionExterna = @vsDescripcionExterna ,
                DescripcionExtIngles = @vsDescripcionIngles
        WHERE   Id = @iId
                AND ts = @tspts
