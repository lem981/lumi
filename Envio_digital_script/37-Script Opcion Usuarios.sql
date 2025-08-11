DECLARE @rolAdmin INT
  SET @rolAdmin=1

DECLARE @menuChildItemID int
DECLARE @funcionPadreID int

SET @funcionPadreID = (SELECT Funcion_ID from dbo.Funcion WHERE Funcion_Nombre= 'Envío Digital')

SELECT @menuChildItemID = (MAX(Funcion_Id))+1 FROM dbo.Funcion  
INSERT INTO dbo.Funcion(Funcion_ID,Funcion_Nombre,Funcion_Referencia,Funcion_EsMenu,Funcion_Nivel_Menu,Funcion_Padre_ID,Orden_Jerarquico)
VALUES (@menuChildItemID,'Comprobar usuarios','MaterialDigitalUsuarios.aspx',1,2,@funcionPadreID,2400)

INSERT INTO Rol_Funcion (Rol_ID,Funcion_ID)
VALUES (@rolAdmin,@menuChildItemID)