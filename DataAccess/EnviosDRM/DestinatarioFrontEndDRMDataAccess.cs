using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities.EnviosDRM;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using System.Data.SqlClient;


namespace Lumini.DataAccess.EnviosDRM
{
    public class DestinatarioFrontEndDRMDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<DestinatarioDRMFrontEnd> _adapter = new EntityAdapter<DestinatarioDRMFrontEnd>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("IdEnvio", "IdEnvio");
            mappings.Add("Activo", "Activo");
            mappings.Add("enviado", "enviado");
            mappings.Add("IdUsuario", "IdUsuario");
            mappings.Add("IdUsuarioPublishing", "IdUsuarioPublishing");
            mappings.Add("IdDestinatario", "IdDestinatario");
            mappings.Add("ParaUso", "ParaUso");
            mappings.Add("Institucion", "Institucion");
            return mappings;
        }

        /// <summary>
        /// Retorna un objeto <see cref="Destinatario"/>, segun su UserName.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="Destinatario" /></param>
        /// <returns>Un objeto <see cref="Destinatario"/>.</returns>
        public DestinatarioDRMFrontEnd GetByUserName(string adNickName)
        {
            DestinatarioDRMFrontEnd destinatario;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Destinatario_GetByUserName_sp", adNickName))
            {
                destinatario = this._adapter.ExecuteOne(reader, _mappings);
            }

            return destinatario;
        }

        /// <summary>
        /// Retorna un objeto <see cref="Destinatario"/>, segun su Mail.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="Destinatario" /></param>
        /// <returns>Un objeto <see cref="Destinatario"/>.</returns>
        public DestinatarioDRMFrontEnd GetByMail(string mail)
        {
            DestinatarioDRMFrontEnd destinatario;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Destinatario_GetByMail_sp", mail))
            {
                destinatario = this._adapter.ExecuteOne(reader, _mappings);
            }

            return destinatario;
        }

        public List<DestinatarioDRMFrontEnd> GetList(EnvioDRMFrontEnd envio)
        {
            List<DestinatarioDRMFrontEnd> destinatarios;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Destinatario_Get_sp", DBNull.Value, envio.IdEnvio))
            {
                destinatarios = (List<DestinatarioDRMFrontEnd>)this._adapter.Execute(reader, _mappings);
            }

           
            return destinatarios;
        }

    }
}
