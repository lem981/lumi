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
using Lumini.BusinessEntities.EnviosDRM;

namespace Lumini.DataAccess.EnviosDRM
{
    public class EnvioDRMDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<EnvioDRM> _adapter = new EntityAdapter<EnvioDRM>();
        private static PropertyMappingCollection _mappings = InitMappings(false);
        private static PropertyMappingCollection _enviadosMappings = InitMappings(true);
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
            mappings.Add("Usuario", "UsuarioSecretaria");
            mappings.Add("LinkFrontEnd", "LinkFrontEnd");
            mappings.Add("UsuarioModificacion", "UsuarioModificacion");
            mappings.Add("EstadoAnterior", "EstadoAnterior");
            mappings.Add("VersionCarpeta", "VersionCarpeta");
            mappings.Add("CampusVirtual", "CampusVirtual");
            mappings.Add("Descripcion", "Descripcion");
            mappings.Add("Copias", "Copias");
            mappings.Add("FechaCaducidad", "FechaCaducidad");
            mappings.Add("PesoZip", "PesoZip");
            mappings.Add("isPublishing", "isPublishing");
         

            if (enviados)
            {
                mappings.Add("FechaEnviado", "FechaEnviado");
            }
            return mappings;
        }

        
        /// <summary>
        /// Retorna un objeto <see cref="Envio"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="Envio" /></param>
        /// <returns>Un objeto <see cref="Envio"/>.</returns>
        public EnvioDRM Get(int id)
        {
            EnvioDRM envio;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Get_sp", id))
            {
                envio = this._adapter.ExecuteOne(reader, _mappings);
            }

            envio.SetUnModified();

            return envio;
        }

        /// <summary>
        /// Retorna todos los envios
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<EnvioDRM> GetList()
        {
            List<EnvioDRM> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Get_sp", DBNull.Value))
            {
                objects = (List<EnvioDRM>)this._adapter.Execute(reader, _mappings);
            }

            objects.ForEach(e => e.SetUnModified());

            return objects;
        }

        public List<EnvioDRM> GetEnvios(int IdEnvio, int IdEstado, int IdEstado2, string Usuario, DateTime? FechaDesde, string Descripcion)
        {
            List<EnvioDRM> envios;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Get_Envios_sp", IdEnvio != 0 ? (Object)IdEnvio : DBNull.Value, IdEstado != 0 ? (Object)IdEstado : DBNull.Value, IdEstado2 != 0 ? (Object)IdEstado2 : DBNull.Value, (object)Usuario ?? DBNull.Value, (object)FechaDesde ?? DBNull.Value, Descripcion != string.Empty ? (Object)Descripcion : DBNull.Value))
            {
                envios = (List<EnvioDRM>)this._adapter.Execute(reader, _mappings);
            }
            return envios;
        }

        public List<EnvioDRM> GetEnvios(int IdEstado, int IdEstado2, string Usuario, DateTime? FechaDesde, string Descripcion)
        {
            List<EnvioDRM> envios;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Get_Envios_sp", DBNull.Value, IdEstado != 0 ? (Object)IdEstado : DBNull.Value, IdEstado2 != 0 ? (Object)IdEstado2 : DBNull.Value, (object)Usuario ?? DBNull.Value, (object)FechaDesde ?? DBNull.Value, Descripcion != string.Empty ? (Object)Descripcion : DBNull.Value))
            {
                envios = (List<EnvioDRM>)this._adapter.Execute(reader, _mappings);
            }
            return envios;
        }

        public List<EnvioDRM> GetIdEnvios(int IdEstado, int IdEstado2, string Usuario, DateTime? FechaDesde)
        {
            List<EnvioDRM> envios;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Get_Id_sp", IdEstado != 0 ? (Object)IdEstado : DBNull.Value, IdEstado2 != 0 ? (Object)IdEstado2 : DBNull.Value, (object)Usuario ?? DBNull.Value, (object)FechaDesde ?? DBNull.Value))
            {
                envios = (List<EnvioDRM>)this._adapter.Execute(reader, _mappings);
            }
            return envios;
        }

        public void Update(EnvioDRM envio)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_DRM_Upd_sp", envio.IdEnvio, envio.FechaCreacion, envio.IdEstado, envio.FechaEstado, (object)envio.MotivoUltimoRechazo ?? DBNull.Value, (object)envio.UsuarioCreacion ?? DBNull.Value, (object)envio.Usuario ?? DBNull.Value,(object)envio.LinkFrontEnd?? DBNull.Value, envio.UsuarioModificacion,(object)envio.VersionCarpeta??DBNull.Value, envio.CampusVirtual, envio.Descripcion, envio.Copias, envio.FechaCaducidad, envio.PesoZip, envio.isPublishing);
        }

        public int Insert(EnvioDRM envio)
        {
            Database db = DatabaseFactory.CreateDatabase();
            var ultimoIdentity = db.ExecuteScalar("Envio_DRM_Ins_sp", envio.IdEnvio, envio.FechaCreacion, envio.IdEstado, envio.FechaEstado, (object)envio.MotivoUltimoRechazo ?? DBNull.Value, (object)envio.UsuarioCreacion ?? DBNull.Value, (object)envio.Usuario ?? DBNull.Value, (object)envio.LinkFrontEnd ?? DBNull.Value, (object)envio.VersionCarpeta ?? DBNull.Value, envio.CampusVirtual, envio.Descripcion, envio.Copias, envio.FechaCaducidad, envio.PesoZip, envio.isPublishing); 
            return Convert.ToInt32(ultimoIdentity);
        }

        /// <summary>
        /// Elimina un objeto <see cref="Pais"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="Pais" /></param>
        public int Delete(int id)
        {
            Database db = DatabaseFactory.CreateDatabase();
            try
            {
                return (db.ExecuteNonQuery("Envio_DRM_Del_sp", id));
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

        public void RechazarEnvio(EnvioDRM envio)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_DRM_Upd_Rechazo_sp", envio.IdEnvio, (object)envio.MotivoUltimoRechazo ?? DBNull.Value);
        }

        public void CambioEstado(EnvioDRM envio)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_DRM_Upd_CambioEstado_sp", envio.IdEnvio, envio.IdEstado, envio.Usuario ?? string.Empty);
        }

        public void ActualizarVersion(EnvioDRM envio) 
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_DRM_Upd_ActualizarVersion_sp", envio.IdEnvio, envio.VersionCarpeta);
       
        }
        /// <summary>
        /// Retorna todos los envios
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<EnvioDRM> GetListEnCalidad()
        {
            List<EnvioDRM> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_EnCalidad_Get_sp"))
            {
                objects = (List<EnvioDRM>)this._adapter.Execute(reader, _mappings);
            }

            objects.ForEach(e => e.SetUnModified());

            return objects;
        }

        public List<EnvioDRM> GetListEnviado()
        {
            List<EnvioDRM> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Get_Enviados_sp"))
            {
                objects = (List<EnvioDRM>)this._adapter.Execute(reader, _enviadosMappings);
            }

            objects.ForEach(e => e.SetUnModified());

            return objects;
        }

        public List<EnvioDRM> GetListNoEnviado()
        {
            List<EnvioDRM> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Get_NoEnviados_sp"))
            {
                objects = (List<EnvioDRM>)this._adapter.Execute(reader, _enviadosMappings);
            }

            objects.ForEach(e => e.SetUnModified());

            return objects;
        }

        public List<EnvioDRM> GetListEnviadoEliminador()
        {
            List<EnvioDRM> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Get_Enviados_Eliminador_sp"))
            {
                objects = (List<EnvioDRM>)this._adapter.Execute(reader, _enviadosMappings);
            }

            objects.ForEach(e => e.SetUnModified());

            return objects;
        }

       
    }
}
