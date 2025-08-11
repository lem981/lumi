CREATE TABLE [dbo].[MaterialAcademico_PersonasDelegados] (
    [Id_Persona]           INT NOT NULL,
    [Id_MaterialAcademico] INT NULL,
    CONSTRAINT [uc_PersonID] UNIQUE NONCLUSTERED ([Id_Persona] ASC, [Id_MaterialAcademico] ASC)
);

