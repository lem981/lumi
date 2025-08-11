
CREATE PROCEDURE [dbo].[CambiarEstado_sp]
        @idMaterialAcademico INT ,
        @idEstado INT
AS 
        BEGIN TRANSACTION		

        UPDATE  MaterialAcademico
        SET     Id_Estado = @idEstado,
        FechaCambioEstado = getdate()
        WHERE   id = @idMaterialAcademico

insert into materialAcademicoHistoricoEstados (id_materialacademico, fechadesde, id_estado, observaciones)
values (@idMaterialAcademico , getdate(), @idEstado, '')

        IF ( @@Error > 0 ) 
                ROLLBACK TRANSACTION
	
        COMMIT TRANSACTION

