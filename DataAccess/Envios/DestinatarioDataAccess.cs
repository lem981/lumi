using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities.Envios;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using System.Data.SqlClient;


namespace Lumini.DataAccess.Envios
{
    public class DestinatarioDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<Destinatario> _adapter = new EntityAdapter<Destinatario>();
        private EntityAdapter<Equipo> _adapterEquipo = new EntityAdapter<Equipo>();
        private static PropertyMappingCollection _mappings = InitMappings();
        private static PropertyMappingCollection _equipomappings = InitEquipoMappings();
        private static PropertyMappingCollection _destinatariosmappings = InitDestinatariosMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("TipoDocumento", "TipoDocumento");
            mappings.Add("Documento", "Documento");
            mappings.Add("IdEnvio", "IdEnvio");
            mappings.Add("EMail", "E-Mail");
            mappings.Add("Apellido", "Apellido");
            mappings.Add("Nombre", "Nombre");
            mappings.Add("SegundoNombre", "SegundoNombre");
            mappings.Add("Activo", "Activo");
            mappings.Add("EsOrigenCRM", "EsOrigenCRM");
            mappings.Add("enviado", "enviado");
            mappings.Add("ADNickName", "ADNickName");
            mappings.Add("IdSiebel", "IdSiebel");
            mappings.Add("IdDestinatario", "IdDestinatario");
            mappings.Add("Password", "Password");
            mappings.Add("Excluido", "Excluido");
            mappings.Add("Equipo", "Equipo");
            return mappings;
        }


        private static PropertyMappingCollection InitEquipoMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("NombreEquipo", "NombreEquipo");
            return mappings;
        }

        private static PropertyMappingCollection InitDestinatariosMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("ADNickName", "ADNickName");
            return mappings;
        }


        /// <summary>
        /// Retorna un objeto <see cref="Destinatario"/>, segun su primary key.
        /// </summary>
        /// <param name="adNickName">El NickName del objeto <see cref="Destinatario" /></param>
        /// <returns>Un objeto <see cref="Destinatario"/>.</returns>
        public Destinatario GetByUserName(string adNickName)
        {
            Destinatario destinatario;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Destinatario_GetByUserName_sp", adNickName))
            {
                destinatario = this._adapter.ExecuteOne(reader, _mappings);
            }

            destinatario.SetUnModified();
            return destinatario;
        }

        /// <summary>
        /// Retorna un objeto <see cref="Destinatario"/>, segun su primary key.
        /// </summary>
        /// <param name="adNickName">El NickName del objeto <see cref="Destinatario" /></param>
        /// <param name="idEnvio">El id del Envio del objeto <see cref="Destinatario" /></param>
        /// <returns>Un objeto <see cref="Destinatario"/>.</returns>
        public Destinatario GetByUserAndEnvio(string adNickName, int idEnvio)
        {
            Destinatario destinatario;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Destinatario_GetByUserAndEnvio_sp", adNickName, idEnvio))
            {
                destinatario = this._adapter.ExecuteOne(reader, _mappings);
            }

            destinatario.SetUnModified();
            return destinatario;
        }

        /// <param name="adNickName">El NickName del objeto <see cref="Destinatario" /></param>
        /// <returns>Un objeto <see cref="Destinatario"/>.</returns>
        public Destinatario CredencialesEnviadas(string adNickName)
        {
            Destinatario destinatario;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Destinatario_Enviado_Get_sp", adNickName))
            {
                destinatario = this._adapter.ExecuteOne(reader, _mappings);
            }
            return destinatario;
        }

        /// <summary>
        /// Retorna un objeto <see cref="Destinatario"/>, segun su primary key.
        /// </summary>
        /// <param name="destinatario">El objeto <see cref="Destinatario" /></param>
        /// <returns>Un objeto <see cref="Destinatario"/>.</returns>
        public Destinatario Get(Destinatario destinatario)
        {
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Destinatario_Get_sp", destinatario.IdDestinatario, destinatario.IdEnvio))
            {
                destinatario = this._adapter.ExecuteOne(reader, _mappings);
            }

            destinatario.SetUnModified();
            return destinatario;
        }

        public List<Destinatario> GetList(Envio envio)
        {
            List<Destinatario> destinatarios;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Destinatario_Get_sp", DBNull.Value, envio.IdEnvio))
            {
                destinatarios  = (List<Destinatario>)this._adapter.Execute(reader, _mappings);
            }

            destinatarios.ForEach(a => a.SetUnModified());
            return destinatarios;
        }


        public List<Destinatario> GetListMiracionUsuarios(string usuarioCalidad)
        {
            List<Destinatario> destinatarios;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_GetAll", usuarioCalidad))
            {
                destinatarios = (List<Destinatario>)this._adapter.Execute(reader, _destinatariosmappings);
            }

            return destinatarios;
        }

        /// <summary>
        /// Inserta un objeto <see cref="Destinatario"/> en la base de datos.
        /// <seealso cref="Update"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="destinatario">El objeto <see cref="Destinatario" /></param>
        public int Insert(Destinatario destinatario)
        {
            Database db = DatabaseFactory.CreateDatabase();
            var ultimoIdentity = db.ExecuteScalar("Envio_Destinatario_Ins_sp", destinatario.TipoDocumento, destinatario.Documento, destinatario.IdEnvio, destinatario.EMail, destinatario.Apellido, destinatario.Nombre, destinatario.SegundoNombre, destinatario.Activo, destinatario.EsOrigenCRM, destinatario.enviado, destinatario.ADNickName, destinatario.IdSiebel, destinatario.Password, destinatario.Excluido, destinatario.Equipo);
            return Convert.ToInt32(ultimoIdentity);
        }

        /// <summary>
        /// Actualiza un objeto <see cref="Destinatario"/> en la base de datos.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="destinatario">El objeto <see cref="Destinatario" /></param>
        public void Update(Destinatario destinatario)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Destinatario_Upd_sp", destinatario.TipoDocumento, destinatario.Documento, destinatario.IdEnvio, destinatario.EMail, destinatario.Apellido, destinatario.Nombre, destinatario.SegundoNombre, destinatario.Activo, destinatario.EsOrigenCRM, destinatario.enviado, destinatario.ADNickName, destinatario.IdSiebel, destinatario.IdDestinatario, destinatario.Password, destinatario.Excluido, destinatario.Equipo);
        }


        /// <summary>
        /// Actualiza un objeto <see cref="Destinatario"/> en la base de datos.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="userPrincipalName">/></param>
        /// <param name="adNickName">/></param>
        public void UpdateUsuario(string userPrincipalName, string adNickName)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Destinatario_Upd_spMG", userPrincipalName, adNickName);
        }

        /// <summary>
        /// Elimina un objeto <see cref="Destinatario"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="destinatario">El objeto <see cref="Destinatario" /></param>
        public int Delete(Destinatario destinatario)
        {
            Database db = DatabaseFactory.CreateDatabase();
            try
            {
                return (db.ExecuteNonQuery("Envio_Destinatario_Del_sp", destinatario.IdDestinatario, destinatario.IdEnvio));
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
        public void UpdateEnviado(Destinatario destinatario)
        {
            var db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Destinatario_Enviado_Upd_sp", destinatario.IdDestinatario, destinatario.IdEnvio, destinatario.enviado);
        }


        /// <summary>
        /// Obtiene los equipos del envio
        /// </summary>
        /// <param name="envio"></param>
        public List<Equipo> GetAllEquipos(Envio envio)
        {
            List<Equipo> equipos = new List<Equipo>();
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Destinatario_Equipos_Get_sp", DBNull.Value, envio.IdEnvio))
            {
                equipos = (List<Equipo>)this._adapterEquipo.Execute(reader, _equipomappings);
            }
            
            
            return equipos;
        }
    }
}
