using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities.Envios;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;

namespace Lumini.DataAccess.EnviosDRM
{
    public class EnvioDRMFrontEndDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<Lumini.BusinessEntities.EnviosDRM.EnvioDRMFrontEnd> _adapter = new EntityAdapter<Lumini.BusinessEntities.EnviosDRM.EnvioDRMFrontEnd>();
        private static PropertyMappingCollection _mappings = InitMappings(false);
        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings(bool enviados)
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();

            mappings.Add("IdEnvio", "IdEnvio");
            mappings.Add("FechaCreacion", "FechaCreacion");
            mappings.Add("IdEstado", "IdEstado");
            mappings.Add("FechaEstado", "FechaEstado");
            mappings.Add("MotivoUltimoRechazo", "MotivoUltimoRechazo");
            mappings.Add("UsuarioCreacion", "UsuarioCreacion");
            mappings.Add("UsuarioSecretaria", "UsuarioSecretaria");
            mappings.Add("LinkFrontEnd", "LinkFrontEnd");
            mappings.Add("UsuarioModificacion", "UsuarioModificacion");
            //   mappings.Add("EstadoAnterior", "EstadoAnterior");
            mappings.Add("VersionCarpeta", "VersionCarpeta");
            mappings.Add("CampusVirtual", "CampusVirtual");
            mappings.Add("Descripcion", "Descripcion");
            mappings.Add("Copias", "Copias");
            mappings.Add("FechaCaducidad", "FechaCaducidad");
            mappings.Add("PesoZip", "PesoZip");
            mappings.Add("isPublishing", "isPublishing");
           


            return mappings;
        }



        public List<Lumini.BusinessEntities.EnviosDRM.EnvioDRMFrontEnd> GetAllEnviosDRM(string username)
        {
            List<Lumini.BusinessEntities.EnviosDRM.EnvioDRMFrontEnd> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Get_EnviosUserName_sp", username))
            {
                objects = (List<Lumini.BusinessEntities.EnviosDRM.EnvioDRMFrontEnd>)this._adapter.Execute(reader, _mappings);
            }

            return objects;
        }

        public Lumini.BusinessEntities.EnviosDRM.EnvioDRMFrontEnd Get(int id)
        {
            Lumini.BusinessEntities.EnviosDRM.EnvioDRMFrontEnd envio;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Get_sp", id))
            {
                envio = this._adapter.ExecuteOne(reader, _mappings);
            }


            return envio;
        }


       
    }
}
