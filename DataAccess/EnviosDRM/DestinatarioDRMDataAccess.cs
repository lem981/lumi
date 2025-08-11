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
    public class DestinatarioDRMDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<DestinatarioDRM> _adapter = new EntityAdapter<DestinatarioDRM>();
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
            mappings.Add("IdDestinatario", "IdDestinatario");
            mappings.Add("IdUsuarioPublishing", "IdUsuarioPublishing");
            mappings.Add("ParaUso", "ParaUso");
            mappings.Add("Institucion", "Institucion");
            return mappings;
        }

        /// <summary>
        /// Retorna un objeto <see cref="Destinatario"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="Destinatario" /></param>
        /// <returns>Un objeto <see cref="Destinatario"/>.</returns>
        public DestinatarioDRM GetByEMail(string email)
        {
            DestinatarioDRM destinatario;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Destinatario_GetByEmail_sp", email))
            {
                destinatario = this._adapter.ExecuteOne(reader, _mappings);
            }

            destinatario.SetUnModified();
            return destinatario;
        }

        /// <summary>
        /// Retorna un objeto <see cref="Destinatario"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="Destinatario" /></param>
        /// <returns>Un objeto <see cref="Destinatario"/>.</returns>
        public DestinatarioDRM GetByUserAndEnvio(string adNickName, int idEnvio)
        {
            DestinatarioDRM destinatario;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Destinatario_GetByUserAndEnvio_sp", adNickName, idEnvio))
            {
                destinatario = this._adapter.ExecuteOne(reader, _mappings);
            }

            destinatario.SetUnModified();
            return destinatario;
        }

        public DestinatarioDRM CredencialesEnviadas(string adNickName)
        {
            DestinatarioDRM destinatario;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Destinatario_Enviado_Get_sp", adNickName))
            {
                destinatario = this._adapter.ExecuteOne(reader, _mappings);
            }
            return destinatario;
        }

        /// <summary>
        /// Retorna un objeto <see cref="Destinatario"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="Destinatario" /></param>
        /// <returns>Un objeto <see cref="Destinatario"/>.</returns>
        public DestinatarioDRM Get(DestinatarioDRM destinatario)
        {
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Destinatario_Get_sp", destinatario.IdDestinatario, destinatario.IdEnvio))
            {
                destinatario = this._adapter.ExecuteOne(reader, _mappings);
            }

            destinatario.SetUnModified();
            return destinatario;
        }

        public List<DestinatarioDRM> GetList(EnvioDRM envio)
        {
            List<DestinatarioDRM> destinatarios;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Destinatario_Get_sp", DBNull.Value, envio.IdEnvio))
            {
                destinatarios = (List<DestinatarioDRM>)this._adapter.Execute(reader, _mappings);
            }

            destinatarios.ForEach(a => a.SetUnModified());
            return destinatarios;
        }

        public int Insert(DestinatarioDRM destinatario)
        {
            Database db = DatabaseFactory.CreateDatabase();
            var ultimoIdentity = db.ExecuteScalar("Envio_DRM_Destinatario_Ins_sp", destinatario.IdEnvio, destinatario.Activo, destinatario.enviado, destinatario.IdUsuario, destinatario.IdUsuarioPublishing, destinatario.ParaUso, destinatario.Institucion);
            return Convert.ToInt32(ultimoIdentity);
        }

        public void Update(DestinatarioDRM destinatario)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_DRM_Destinatario_Upd_sp", destinatario.IdEnvio, destinatario.Activo, destinatario.enviado, destinatario.IdDestinatario, destinatario.IdUsuario, destinatario.IdUsuarioPublishing, destinatario.ParaUso, destinatario.Institucion);
        }

        /// <summary>
        /// Elimina un objeto <see cref="Pais"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="Pais" /></param>
        public int Delete(DestinatarioDRM destinatario)
        {
            Database db = DatabaseFactory.CreateDatabase();
            try
            {
                return (db.ExecuteNonQuery("Envio_DRM_Destinatario_Del_sp", destinatario.IdDestinatario, destinatario.IdEnvio));
            }
            catch (SqlException ex)
            {
                if (ex.Number == Constantes.SQL_ERROR_FK)
                    throw new Exception(Lumini.BusinessEntities.WebConfigEntity.GetValueByKay(Lumini.BusinessEntities.KEYs.MENSAJE_ELIMINAR_ELEMENTO_ERROR_RELACIONES));
                else
                    throw new Exception(ex.Message);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int GetTipoDocumentoId(string tipoDocumento)
        {
            Database db = DatabaseFactory.CreateDatabase();
            var idDocumento = db.ExecuteScalar("TipoDocumentoByNombre_Get_sp", tipoDocumento);
            return Convert.ToInt32(idDocumento);
        }

        /// <summary>
        /// Actualiza el campo "Enviado" del destinatario.
        /// </summary>
        /// <param name="destinatario"></param>
        public void UpdateEnviado(DestinatarioDRM destinatario)
        {
            var db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_DRM_Destinatario_Enviado_Upd_sp", destinatario.IdDestinatario, destinatario.IdEnvio, destinatario.enviado);
        }
    }
}
