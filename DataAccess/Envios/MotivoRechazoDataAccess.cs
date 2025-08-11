using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using QServices.ComponentLibrary.Collections.Adapters;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using System.Data.SqlClient;

namespace Lumini.DataAccess.Envios
{
    public class MotivoRechazoDataAccess
    {

        private EntityAdapter<MotivoRechazo> _adapter = new EntityAdapter<MotivoRechazo>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("IdMotivo", "IdMotivo");
            mappings.Add("Descripcion", "Descripcion");

            return mappings;
        }

        public List<MotivoRechazo> GetList()
        {
            List<MotivoRechazo> motivoRechazos;
            Database db = DatabaseFactory.CreateDatabase();

            using (IDataReader reader = db.ExecuteReader("Envio_MotivoRechazo_Get_sp"))
            {
                motivoRechazos = (List<MotivoRechazo>)this._adapter.Execute(reader, _mappings);
            }
            return motivoRechazos;
        }

    }
}
