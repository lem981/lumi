using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.EnviosDRM;
using QServices.ComponentLibrary.Collections.Adapters;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using System.Data.SqlClient;

namespace Lumini.DataAccess.EnviosDRM
{
    public class UsuarioDRMDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<UsuarioDRM> _adapter = new EntityAdapter<UsuarioDRM>();

        private static PropertyMappingCollection MappingUsuario()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("UsuarioID", "UsuarioID");
            mappings.Add("UserName", "UserName");
            mappings.Add("Email", "Email");
            mappings.Add("Nombre", "Nombre");
            mappings.Add("SegundoNombre", "SegundoNombre");
            mappings.Add("Apellido", "Apellido");
            mappings.Add("Password", "Password");
            mappings.Add("CredencialesEnviadas", "CredencialesEnviadas");
            return mappings;
        }

        public UsuarioDRM GetUsuario(string Email)
        {
            UsuarioDRM usuario = new UsuarioDRM();
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Usuario_Get_sp", Email))
            {
                usuario = (UsuarioDRM)this._adapter.ExecuteOne(reader, MappingUsuario());
            }
            return usuario;
        }

        public UsuarioDRM GetById(int id)
        {
            UsuarioDRM usuario = new UsuarioDRM();
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Usuario_GetById_sp", id))
            {
                usuario = (UsuarioDRM)this._adapter.ExecuteOne(reader, MappingUsuario());
            }
            return usuario;
        }

        public int Insert(UsuarioDRM usuario)
        {
            Database db = DatabaseFactory.CreateDatabase();
            var ultimoIdentity = db.ExecuteScalar("Envio_DRM_Usuario_Ins_sp", usuario.UserName, usuario.Email, usuario.Nombre,usuario.Apellido, usuario.SegundoNombre,  (object)usuario.Password ?? DBNull.Value, usuario.CredencialesEnviadas);
            return Convert.ToInt32(ultimoIdentity);
        }

        public void Update(UsuarioDRM usuario)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_DRM_Usuario_Upd_sp", usuario.UsuarioID, usuario.Nombre, usuario.Apellido, usuario.SegundoNombre, usuario.CredencialesEnviadas);
        }

        public void CredencialesEnviadas(string Email)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_DRM_Usuario_CredencialesEnviadas_sp", Email);

        }

        public int Delete(UsuarioDRM usuario)
        {
            Database db = DatabaseFactory.CreateDatabase();
            try
            {
                return (db.ExecuteNonQuery("Envio_DRM_Usuario_Del_sp", usuario.UsuarioID));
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
    }
}
