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
    public class UsuarioDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<Usuario> _adapter = new EntityAdapter<Usuario>();

        private static PropertyMappingCollection MappingUsuario()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("UsuarioID", "UsuarioID");
            mappings.Add("ADNickName", "ADNickName");
            mappings.Add("Password", "Password");
            mappings.Add("CredencialesEnviadas", "CredencialesEnviadas");
            return mappings;
        }

        public Usuario GetUsuario(string AdNickName)
        {
            Usuario usuario = new Usuario();
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Usuario_Get_sp", AdNickName))
            {
                usuario = (Usuario)this._adapter.ExecuteOne(reader, MappingUsuario());
            }
            return usuario;
        }


        public int Insert(Usuario usuario)
        {
            Database db = DatabaseFactory.CreateDatabase();
            var ultimoIdentity = db.ExecuteScalar("Envio_Usuario_Ins_sp", usuario.ADNickName, (object)usuario.Password ?? DBNull.Value, usuario.CredencialesEnviadas);
            return Convert.ToInt32(ultimoIdentity);
        }

        public void Update(Usuario usuario)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Usuario_Upd_sp", usuario.ADNickName, usuario.CredencialesEnviadas);
        }

        public void UpdateADNickName(string userPrincipalName, string adNickName)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Usuario_UpdateAll_sp", userPrincipalName, adNickName);
        }

        public void CredencialesEnviadas(string ADNickName)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Usuario_CredencialesEnviadas_sp", ADNickName);

        }

        public int Delete(Usuario usuario)
        {
            Database db = DatabaseFactory.CreateDatabase();
            try
            {
                return (db.ExecuteNonQuery("Envio_Usuario_Del_sp", usuario.UsuarioID));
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
