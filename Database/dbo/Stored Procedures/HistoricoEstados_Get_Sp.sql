CREATE PROCEDURE [dbo].[HistoricoEstados_Get_Sp]
        @idMaterialAcademico INT
AS ------------------------------------------------------------------------------------
-- Retorno el historial para el material seleccionado	
------------------------------------------------------------------------------------
        SELECT  ma.codigo ,
                ma.Titulo ,
                hi.observaciones ,
                e.descripcion
        FROM    materialAcademico ma
                INNER JOIN materialAcademicoHistoricoEstados hi
                ON ma.id = hi.id_materialAcademico
                INNER JOIN Estado e
                ON ma.id_estado = e.id
        WHERE   ma.id = @idMaterialAcademico


------------------------------------------------------------------------------------
-- Retorno los destinatarios del mail
------------------------------------------------------------------------------------
        SELECT  powner.email EmailOwner ,
                delegados.email Delegados
        FROM    MaterialAcademico ma
                LEFT JOIN MaterialAcademico_PersonasDelegados pd
                ON pd.id_materialacademico = ma.id
                LEFT JOIN Persona delegados
                ON pd.id_Persona = delegados.id
                INNER JOIN persona powner
                ON ma.id_persona_Creacion = powner.id
        WHERE   ma.id = @idMaterialAcademico
