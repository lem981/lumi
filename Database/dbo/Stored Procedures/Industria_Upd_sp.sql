CREATE PROCEDURE [dbo].[Industria_Upd_sp]
        @iId INT ,
        @vsCodigo VARCHAR(50) ,
        @vsDescripcion VARCHAR(100) ,
        @iId_SectorEspecifico INT ,
        @tspts TIMESTAMP
AS 
        UPDATE  Industria
        SET     Codigo = @vsCodigo ,
                Descripcion = @vsDescripcion ,
                Id_SectorEspecifico = @iId_SectorEspecifico
        WHERE   Id = @iId
