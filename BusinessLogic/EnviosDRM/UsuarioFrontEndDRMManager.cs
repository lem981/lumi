using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessLogic.EnviosDRM;
using Lumini.BusinessEntities.EnviosDRM;
using Lumini.BusinessLogic.Security;
using System.IO;
using Lumini.DataAccess.EnviosDRM;
using System.DirectoryServices;
using System.Configuration;
using System.Text.RegularExpressions;
using System.Data;

namespace Lumini.BusinessLogic.EnviosDRM
{
    public class UsuarioFrontEndDRMManager
    {
        private SecurityManager _securityManager                    = new SecurityManager();
        private UsuarioFrontEndDRMDataAccess _usuarioDRMDataAccess  = new UsuarioFrontEndDRMDataAccess();

        string LADP_PAHT { get { return ConfigurationSettings.AppSettings["LDAP_PATH"]; } }
        string LADP_USER { get { return ConfigurationSettings.AppSettings["LADP_USER"]; } }
        string LADP_PASS { get { return ConfigurationSettings.AppSettings["LADP_PASS"]; } }
        string INTERVALO_NUEVO_USUARIO_AD { get { return ConfigurationSettings.AppSettings["INTERVALO_NUEVO_USUARIO_AD"]; } }
        DirectoryEntry LADP_ROOT { get { return (new DirectoryEntry(LADP_PAHT, LADP_USER, LADP_PASS)); } }

        public bool VerificarLogIn(string userName, string password)
        {
            return _securityManager.VerificarLogIn(userName, password);
        }

        public bool ExisteUsuario(string username)
        {
            var usuario = _usuarioDRMDataAccess.GetUsuario(username);
            return usuario != null;
        }

        public bool Login(string username, string password)
        {
            if (!ExisteUsuario(username))
               return false;

           UsuarioDRMFrontEnd usuario = (new UsuarioFrontEndDRMManager()).GetByMail(username);
           if (usuario != null && Common.Encryptation.Decrypt(usuario.Password) == password)
                return true;

            return false;
        }

        public bool Login(string username)
        {
            if (!ExisteUsuario(username))
                return false;

            UsuarioDRMFrontEnd usuario = (new UsuarioFrontEndDRMManager()).GetByMail(username);
            if (usuario != null)
                return true;

            return false;
        }

        public UsuarioDRMFrontEnd Get(string ADNickName)
        {
            return _usuarioDRMDataAccess.GetUsuario(ADNickName);
        }

        public UsuarioDRMFrontEnd GetByMail(string mail)
        {
            return _usuarioDRMDataAccess.GetUsuario(mail);
        }

        public string GetUserNameByMailAD(string mail)
        {
            string username = String.Empty;
            DirectorySearcher search = new DirectorySearcher(LADP_ROOT);
            search.Filter = string.Format("(mail={0})", mail);
            search.PropertiesToLoad.Add("SAMAccountName");
            SearchResult result = search.FindOne();

            if (result != null)
            {
                username = result.Properties["SAMAccountName"][0].ToString();
            }

            return username;
        }



        public UsuarioDRMFrontEnd GetById(int id)
        {
            return _usuarioDRMDataAccess.GetById(id);
        }

    }
}
