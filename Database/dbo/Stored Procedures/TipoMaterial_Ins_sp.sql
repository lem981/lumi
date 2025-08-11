
CREATE PROCEDURE [dbo].[TipoMaterial_Ins_sp]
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
        @isGeneroMasculino BIT        
AS 
        INSERT  INTO TipoMaterial
                ( Descripcion ,
                  DescripcionCorta ,
                  CedeDerechos ,
                  PiePagina ,
                  ISBN ,
                  MaterialProvisorio ,
                  Publishing ,
                  SIPLAC ,
                  DescripcionIngles ,
                  Lumini ,
                  DocOblig,
                  ExcluyeNovedad,
                  isGeneroMasculino
                )
        VALUES  (
                  @vsDescripcion ,
                  @vsDescripcionCorta ,
                  @iCedeDerechos ,
                  @iPiePagina ,
                  @iISBN ,
                  @bMaterialProvisorio ,
                  @bPublishing ,
                  @bSIPLAC ,
                  @vsDescripcionIngles ,
                  @bLumini ,
                  @bDocOblig,
                  @ExcluyeNovedad,
                  @isGeneroMasculino
                )
