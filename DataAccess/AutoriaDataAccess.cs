using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
    /// <summary>
    /// Acceso a datos para la entidad Autoria
    /// </summary>
    public class AutoriaDataAccess:DataAccessComponent
    {
        private EntityAdapter<Autoria> _adapter = new EntityAdapter<Autoria>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
		/// Inicializa los mappings entre los campos de la base de datos
		/// y las propiedades del objeto.
		/// </summary>
		/// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("Id", "id");
            mappings.Add("Apellido","Apellido");
            mappings.Add("ContratoFirmadoCheckPI","ContratoFirmadoCheckPI");
            mappings.Add("ContratoFirmadoCheckProf","ContratoFirmadoCheckProf");
            mappings.Add("Cuil","Cuil");
            mappings.Add("Fecha","Fecha");
            mappings.Add("Documento", "docNum");
            mappings.Add("IdMaterialAcademico","Id_MaterialAcademico");
            mappings.Add("IdMencion","Id_Mencion");
            mappings.Add("IdPersona","Id_Persona");
            mappings.Add("Mencion","Mencion");
            mappings.Add("Nombre","Nombre");
            mappings.Add("Observaciones","Observaciones");
            mappings.Add("Orden","Orden");
            mappings.Add("Procedencia","Origen");
            mappings.Add("SegundoNombre","SegundoNombre");
            mappings.Add("TipoDocumento","Tipo");
            mappings.Add("Id_Dear", "Id_Dear");
            mappings.Add("DescripcionEspanol", "DescripcionEspanol");
            mappings.Add("DescripcionPortugues", "DescripcionPortugues");
            mappings.Add("DescripcionIngles", "DescripcionIngles");
                                                                                   
            return mappings;
        }

        /// <summary>
        /// Retorno la auditoria para el material academico
        /// </summary>
        /// <param name="id_MaterialAcademico"></param>
        /// <returns></returns>
        public List<Autoria> GetByMaterialAcademico(int id_MaterialAcademico)
        {
            List<Autoria> objects;
            Database db = DatabaseFactory.CreateDatabase();            
            using (IDataReader reader = db.ExecuteReader("Autoria_ByMaterialAcademico_Sel_sp",id_MaterialAcademico))
            {
                objects = (List<Autoria>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }
        
    }
}


