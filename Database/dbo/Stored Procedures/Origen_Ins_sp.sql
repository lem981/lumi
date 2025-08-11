---------------------------------------------------------------------------
-- Se agrego la funcionalidad para setear el nuevo numero de ID
---------------------------------------------------------------------------
CREATE PROCEDURE [dbo].[Origen_Ins_sp]
        @bTieneConvenio BIT ,
        @vsDescripcion VARCHAR(100) ,
        @vsDescripcionCorta VARCHAR(50)
AS 

		DECLARE @ID INT SET @ID = (SELECT MAX(ID)+1 FROM ORIGEN)	
	
        INSERT  INTO Origen
                ( 
				  id,
				  TieneConvenio ,
                  Descripcion ,
                  DescripcionCorta
                )
        VALUES  (
				  @ID,
                  @bTieneConvenio ,
                  @vsDescripcion ,
                  @vsDescripcionCorta
                )
