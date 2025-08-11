using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities.Envios;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;

namespace Lumini.DataAccess.Envios
{
    public class ActividadFrontEndDataAccess
    {

        private EntityAdapter<ActividadFrontEnd> _adapter = new EntityAdapter<ActividadFrontEnd>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("IdActividad", "IdActividad");
            mappings.Add("IdBloque", "IdBloque");
            mappings.Add("IdEnvio", "IdEnvio");
            mappings.Add("Horario", "Horario");
            mappings.Add("Titulo", "Titulo");
            mappings.Add("EsNueva", "EsNueva");
            mappings.Add("FechaAlta", "FechaAlta");
            return mappings;
        }

        public List<ActividadFrontEnd> GetList(BloqueFrontEnd bloque)
        {
            List<ActividadFrontEnd> actividades;
            Database db = DatabaseFactory.CreateDatabase();

            using (IDataReader reader = db.ExecuteReader("Envio_Actividad_Get_sp", DBNull.Value, bloque.IdBloque, bloque.IdEnvio))
            {
                actividades = (List<ActividadFrontEnd>)this._adapter.Execute(reader, _mappings);
            }

            return actividades;
        }

    }
}
