
CREATE PROCEDURE [dbo].[TipoMaterial_Upd_sp]
        @iId INT ,
        @vsDescripcion VARCHAR(100) ,
        @vsDescripcionCorta VARCHAR(50) ,
        @iCedeDerechos INT ,
        @iPiePagina INT ,
        @iISBN INT ,
        @bMaterialProvisorio BIT ,
        @bPublishing BIT ,
        @bSIPLAC BIT ,
        @vsDescripcionIngles VARCHAR(100) ,
        @bLumini BIT ,
        @bDocOblig BIT,
        @ExcluyeNovedad BIT,
		@isGeneroMasculino bit
AS 
        UPDATE  TipoMaterial
        SET     Descripcion = @vsDescripcion ,
                DescripcionCorta = @vsDescripcionCorta ,
                CedeDerechos = @iCedeDerechos ,
                PiePagina = @iPiePagina ,
                ISBN = @iISBN ,
                MaterialProvisorio = @bMaterialProvisorio ,
                Publishing = @bPublishing ,
                SIPLAC = @bSIPLAC ,
                DescripcionIngles = @vsDescripcionIngles ,
                Lumini = @bLumini ,
                DocOblig = @bDocOblig,
                ExcluyeNovedad = @ExcluyeNovedad
        WHERE   Id = @iId

