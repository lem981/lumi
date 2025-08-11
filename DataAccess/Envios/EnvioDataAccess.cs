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

namespace Lumini.DataAccess.Envios
{
    public class EnvioDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<Envio> _adapter = new EntityAdapter<Envio>();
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
            mappings.Add("Materia", "Materia");
            mappings.Add("Modulo", "Modulo");
            mappings.Add("Edicion", "Edicion");
            mappings.Add("Programa", "Programa");
            mappings.Add("IdEstado", "IdEstado");
            mappings.Add("FechaEstado", "FechaEstado");
            mappings.Add("LineaPrograma", "LineaPrograma");
            mappings.Add("TipoPrograma", "TipoPrograma");
            mappings.Add("IdPrograma", "IdPrograma");
            mappings.Add("IdModulo", "IdModulo");
            mappings.Add("IdMateria", "IdMateria");
            mappings.Add("IdLineaPrograma", "IdLineaPrograma");
            mappings.Add("IdTipoPrograma", "IdTipoPrograma");
            mappings.Add("MotivoUltimoRechazo", "MotivoUltimoRechazo");
            mappings.Add("UsuarioCreacion", "UsuarioCreacion");
            mappings.Add("UsuarioSecretaria", "UsuarioSecretaria");
            mappings.Add("LinkFrontEnd", "LinkFrontEnd");
            mappings.Add("UsuarioModificacion", "UsuarioModificacion");
            mappings.Add("EstadoAnterior", "EstadoAnterior");
            mappings.Add("VersionCarpeta", "VersionCarpeta");
            mappings.Add("CampusVirtual", "CampusVirtual");
            mappings.Add("LinkOneDrive", "LinkOneDrive");
            mappings.Add("UnicoModulo", "UnicoModulo");
            mappings.Add("UrlAulaVirtual", "UrlAulaVirtual");
            mappings.Add("PasswordAulaVirtual", "PasswordAulaVirtual");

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
        public Envio Get(int id)
        {
            Envio envio;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Get_sp", id))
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
        public List<Envio> GetList()
        {
            List<Envio> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Get_sp", DBNull.Value))
            {
                objects = (List<Envio>)this._adapter.Execute(reader, _mappings);
            }

            objects.ForEach(e => e.SetUnModified());

            return objects;
        }

        public List<Envio> GetEnvios(int IdLineaPrograma,int idTipoPrograma, int idPrograma, int IdEdicion, int IdModulo, int IdMateria, int IdEnvio, int IdEstado, int IdEstado2, string UsuarioSecretaria, DateTime? FechaDesde)
        {
            List<Envio> envios;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Get_Envios_sp", IdLineaPrograma != 0 ? (Object)IdLineaPrograma : DBNull.Value,idTipoPrograma != 0 ? (Object)idTipoPrograma : DBNull.Value, idPrograma != 0 ? (Object)idPrograma : DBNull.Value, IdEdicion != 0 ? (Object)IdEdicion.ToString() : DBNull.Value, IdModulo != 0 ? (Object)IdModulo : DBNull.Value, IdMateria != 0 ? (Object)IdMateria : DBNull.Value, IdEnvio != 0 ? (Object)IdEnvio : DBNull.Value, IdEstado != 0 ? (Object)IdEstado : DBNull.Value, IdEstado2 != 0 ? (Object)IdEstado2 : DBNull.Value,  (object) UsuarioSecretaria ?? DBNull.Value , (object)FechaDesde ?? DBNull.Value))
            {
                envios = (List<Envio>)this._adapter.Execute(reader, _mappings);
            }
            return envios;
        }

        public List<Envio> GetIdEnvios(int IdLineaPrograma,int idTipoPrograma, int idPrograma, int IdEdicion, int IdModulo, int IdMateria, int IdEstado, int IdEstado2, string UsuarioSecretaria, DateTime? FechaDesde)
        {
            List<Envio> envios;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Get_Id_sp", IdLineaPrograma != 0 ? (Object)IdLineaPrograma : DBNull.Value, idTipoPrograma != 0 ? (Object)idTipoPrograma : DBNull.Value, idPrograma != 0 ? (Object)idPrograma : DBNull.Value, IdEdicion != 0 ? (Object)IdEdicion.ToString() : DBNull.Value, IdModulo != 0 ? (Object)IdModulo : DBNull.Value, IdMateria != 0 ? (Object)IdMateria : DBNull.Value, IdEstado != 0 ? (Object)IdEstado : DBNull.Value, IdEstado2 != 0 ? (Object)IdEstado2 : DBNull.Value, (object)UsuarioSecretaria ?? DBNull.Value, (object)FechaDesde ?? DBNull.Value))
            {
                envios = (List<Envio>)this._adapter.Execute(reader, _mappings);
            }
            return envios;
        }

        public void Update(Envio envio)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Upd_sp", envio.IdEnvio, envio.FechaCreacion, (object)envio.Materia ?? DBNull.Value, envio.Modulo, envio.Edicion, envio.Programa, envio.IdEstado, envio.FechaEstado, envio.LineaPrograma, envio.TipoPrograma, envio.IdPrograma, envio.IdModulo, (object)envio.IdMateria ?? DBNull.Value, envio.IdLineaPrograma, envio.IdTipoPrograma, (object)envio.MotivoUltimoRechazo ?? DBNull.Value, (object)envio.UsuarioCreacion ?? DBNull.Value, (object)envio.UsuarioSecretaria ?? DBNull.Value,(object)envio.LinkFrontEnd?? DBNull.Value, envio.UsuarioModificacion,(object)envio.VersionCarpeta??DBNull.Value, envio.CampusVirtual,envio.LinkOneDrive, envio.UnicoModulo, envio.UrlAulaVirtual, envio.PasswordAulaVirtual);
        }

        public int Insert(Envio envio)
        {
            Database db = DatabaseFactory.CreateDatabase();
            var ultimoIdentity = db.ExecuteScalar("Envio_Ins_sp", envio.IdEnvio, envio.FechaCreacion, (object)envio.Materia ?? DBNull.Value, envio.Modulo, envio.Edicion, envio.Programa, envio.IdEstado, envio.FechaEstado, envio.LineaPrograma, envio.TipoPrograma, envio.IdPrograma, envio.IdModulo, (object)envio.IdMateria ?? DBNull.Value, envio.IdLineaPrograma, envio.IdTipoPrograma, (object)envio.MotivoUltimoRechazo ?? DBNull.Value, (object)envio.UsuarioCreacion ?? DBNull.Value, (object)envio.UsuarioSecretaria ?? DBNull.Value, (object)envio.LinkFrontEnd ?? DBNull.Value, (object)envio.VersionCarpeta ?? DBNull.Value, envio.CampusVirtual, envio.LinkOneDrive, envio.UnicoModulo, envio.UrlAulaVirtual, envio.PasswordAulaVirtual);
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
                return (db.ExecuteNonQuery("Envio_Del_sp", id));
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

        public void RechazarEnvio(Envio envio)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Upd_Rechazo_sp", envio.IdEnvio, (object)envio.MotivoUltimoRechazo ?? DBNull.Value);
        }

        public void CambioEstado(Envio envio)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Upd_CambioEstado_sp", envio.IdEnvio, envio.IdEstado, envio.UsuarioSecretaria ?? string.Empty);
        }

        public void ActualizarVersion(Envio envio) 
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Upd_ActualizarVersion_sp", envio.IdEnvio, envio.VersionCarpeta);
       
        }
        /// <summary>
        /// Retorna todos los envios
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<Envio> GetListEnCalidad()
        {
            List<Envio> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("EnvioEnCalidad_Get_sp"))
            {
                objects = (List<Envio>)this._adapter.Execute(reader, _mappings);
            }

            objects.ForEach(e => e.SetUnModified());

            return objects;
        }

        public List<Envio> GetListEnviado()
        {
            List<Envio> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Get_Enviados_sp"))
            {
                objects = (List<Envio>)this._adapter.Execute(reader, _enviadosMappings);
            }

            objects.ForEach(e => e.SetUnModified());

            return objects;
        }

        public List<Envio> GetActivos()
        {
            List<Envio> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Get_Activos_sp"))
            {
                objects = (List<Envio>)this._adapter.Execute(reader, _mappings);
            }

            objects.ForEach(e => e.SetUnModified());

            return objects;
        }

        public List<Envio> GetAll()
        {
            List<Envio> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_GetAll"))
            {
                objects = (List<Envio>)this._adapter.Execute(reader, _mappings);
            }

            objects.ForEach(e => e.SetUnModified());

            return objects;
        }

        public List<Envio> GetFinalizados(string xmlEnviosFinalizados)
        {
            List<Envio> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Get_Finalizados_sp", xmlEnviosFinalizados))
            {
                objects = (List<Envio>)this._adapter.Execute(reader, _mappings);
            }

            objects.ForEach(e => e.SetUnModified());

            return objects;
        }

        public List<Envio> GetEnviosProgramasTerminados()
        {
            List<Envio> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Get_Envios_Programas_Terminados"))
            {
                objects = (List<Envio>)this._adapter.Execute(reader, _mappings);
            }

            objects.ForEach(e => e.SetUnModified());

            return objects;
        }

        public Envio GetUltimoModulo(int idPrograma, int idEnvio)
        {
            Envio envio;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Get_Ultimo_Modulo_sp", idPrograma, idEnvio))
            {
                envio = this._adapter.ExecuteOne(reader, _mappings);
            }

            envio.SetUnModified();

            return envio;
        }

        public List<Envio> GetListEnviadoEliminador()
        {
            List<Envio> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Get_Enviados_Eliminador_sp"))
            {
                objects = (List<Envio>)this._adapter.Execute(reader, _enviadosMappings);
            }

            objects.ForEach(e => e.SetUnModified());

            return objects;
        }

        public bool EnvioExistente(int idPrograma, int idModulo, int idMateria) {
            Database db = DatabaseFactory.CreateDatabase();
            bool envioExistente = true;
            using (IDataReader envioCount = db.ExecuteReader("Envio_Get_Count_sp", idPrograma, idModulo, idMateria))
            {

                if (envioCount.Read())
                    envioExistente = Convert.ToInt32(envioCount["EnvioCantidad"]) > 0;
                else
                    envioExistente = true;
            }
            return envioExistente;
        
        }

        public Envio GetEnvioByProgramaModulo(int idPrograma, int IdModulo)
        {
            Envio envio;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Get_Programa_sp", idPrograma != 0 ? (Object)idPrograma : DBNull.Value,  IdModulo != 0 ? (Object)IdModulo : DBNull.Value))
            {
                envio = (Envio)this._adapter.ExecuteOne(reader, _mappings);
            }
            return envio;
        }
    }
}
