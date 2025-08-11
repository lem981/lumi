using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessLogic.Envios;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessLogic.Security;
using System.IO;
using Lumini.DataAccess.Envios;
using System.DirectoryServices;
using System.Configuration;
using System.Text.RegularExpressions;
using System.Data;

namespace Lumini.BusinessLogic.Envios
{
    public class UsuarioManager
    {
        private SecurityManager _securityManager = new SecurityManager();
        private UsuarioDataAccess _usuarioDataAccess = new UsuarioDataAccess();

        string LADP_PAHT { get { return ConfigurationSettings.AppSettings["LDAP_PATH"]; } }
        string LADP_USER { get { return ConfigurationSettings.AppSettings["LADP_USER"]; } }
        string LADP_PASS { get { return ConfigurationSettings.AppSettings["LADP_PASS"]; } }
        string INTERVALO_NUEVO_USUARIO_AD { get { return ConfigurationSettings.AppSettings["INTERVALO_NUEVO_USUARIO_AD"]; } }
        DirectoryEntry LADP_ROOT { get { return (new DirectoryEntry(LADP_PAHT, LADP_USER, LADP_PASS)); } }

        public bool VerificarMail(string mail) 
        {
            return Regex.IsMatch(mail, @"\A(?:[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?\.)+[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?)\Z");
        }

        public void VerificarCRM(List<Usuario> usuarios,int programaId, int materiaId,int edicionId)
        {
            List<Destinatario> participantes = new List<Destinatario>();
            
            if (materiaId == 0)
                participantes=new CrmManager().GetParticipantesByProgramaId(programaId);
            else
                participantes=new CrmManager().GetParticipanteByMatId(materiaId.ToString(), edicionId);

            foreach (var u in usuarios)
            {
                var dniTipoAD = _securityManager.GetTipoDNIUsuario(u.ADNickName);

                if (String.IsNullOrEmpty(dniTipoAD))
                {
                    u.ExisteCRM = false;
                }
                else 
                {
                    string[] splitDniTipo= dniTipoAD.Split('#');
                    
                    u.ExisteCRM = participantes.Any(user => user.TipoDocumento.Equals(splitDniTipo[0]) && user.Documento.Equals(splitDniTipo[1]));
                }
            }
        }



        public bool VerificarLogIn(string userName, string password)
        {
            return _securityManager.VerificarLogIn(userName, password);
        }

        public bool VerificarCredencialesAD(string userPrincipalName)
        {
            DirectorySearcher search = new DirectorySearcher(LADP_ROOT);
            search.Filter = string.Format("(userPrincipalName={0})", userPrincipalName);
            search.PropertiesToLoad.Add("createTimeStamp");
            SearchResult result = search.FindOne();

            if (result != null)
            {
                DateTime fechaCreacionUsuario = System.Convert.ToDateTime(result.Properties["createTimeStamp"][0]);
                return fechaCreacionUsuario >= DateTime.Now.AddDays(System.Convert.ToDouble(INTERVALO_NUEVO_USUARIO_AD));
            }
            else
                return true;
        }

        public List<Usuario> GetUserAndPasswordTxt(string filename)
        {
            var usuarios = new List<Usuario>();

            string line = String.Empty;
            using (StreamReader file = new StreamReader(filename))
            {
                while ((line = file.ReadLine()) != null)
                {
                    Usuario usuario = new Usuario();
                    char[] spliter = new char[] { '\t' };
                    string[] parts = line.Split(spliter, StringSplitOptions.RemoveEmptyEntries);

                    if (parts[0] != null)
                    {
                        usuario.ADNickName = parts[0].Trim();
                    }
                    else
                    {
                        throw new ArgumentNullException("No puede haber un nombre de usuario en blanco");
                    }
                    if (parts.Count() > 1)
                    {
                            usuario.Password = parts[1].Trim();                       
                    } 
                    usuarios.Add(usuario);
                }

                file.Close();

            }

            return usuarios;
        }

        public bool ExisteUsuario(string AdrincipalName)
        {
            var usuario = _usuarioDataAccess.GetUsuario(AdrincipalName);
            return usuario != null;
        }

        public void GuardarUsuario(Usuario u)
        {
            if (String.IsNullOrEmpty(u.Password))
            {
                u.CredencialesEnviadas = true;
                u.Password = null;
                _usuarioDataAccess.Insert(u);
            }
            else
            {
                u.CredencialesEnviadas = false;
                u.Password = Common.Encryptation.Encrypt(u.Password);
                _usuarioDataAccess.Insert(u);
            }
        }

        public void Update(Usuario u)
        {
            _usuarioDataAccess.Update(u);
        }

        public void ActualizarADNickName(string userPrincipalName, string adNickName)
        {
            _usuarioDataAccess.UpdateADNickName(userPrincipalName, adNickName);
        }

        public Usuario Get(string ADNickName)
        {
            return _usuarioDataAccess.GetUsuario(ADNickName);
        }

        public void Delete(Usuario usuario)
        {
            int rowsAffected = this._usuarioDataAccess.Delete(usuario);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }

        public void CredencialesEnviadas(string ADNickName)
        {
            _usuarioDataAccess.CredencialesEnviadas(ADNickName);
        }
    }
}
