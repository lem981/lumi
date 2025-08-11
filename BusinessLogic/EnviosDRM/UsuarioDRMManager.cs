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
using Lumini.BusinessLogic.Envios;

namespace Lumini.BusinessLogic.EnviosDRM
{
    public class UsuarioDRMManager
    {
        private SecurityManager _securityManager = new SecurityManager();
        private UsuarioDRMDataAccess _usuarioDRMDataAccess = new UsuarioDRMDataAccess();

        string LADP_PAHT { get { return ConfigurationSettings.AppSettings["LDAP_PATH"]; } }
        string LADP_USER { get { return ConfigurationSettings.AppSettings["LADP_USER"]; } }
        string LADP_PASS { get { return ConfigurationSettings.AppSettings["LADP_PASS"]; } }
        string INTERVALO_NUEVO_USUARIO_AD { get { return ConfigurationSettings.AppSettings["INTERVALO_NUEVO_USUARIO_AD"]; } }
        DirectoryEntry LADP_ROOT { get { return (new DirectoryEntry(LADP_PAHT, LADP_USER, LADP_PASS)); } }

        public bool VerificarMail(string mail) 
        {
            return Regex.IsMatch(mail, @"\A(?:[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?\.)+[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?)\Z");
        }

     
        public bool ExisteUsuario(string AdNickName)
        {
            var usuario = _usuarioDRMDataAccess.GetUsuario(AdNickName);
            return usuario != null;
        }

        public void GuardarUsuario(UsuarioDRM u)
        {
         
            u.CredencialesEnviadas  = false;
            Random rnd              = new Random();

            var username            = u.UserName.Split('@');
            u.Password              = Common.Encryptation.Encrypt(username[0].ToString().ToLower() + rnd.Next(1000, 9999).ToString());
            
            var id                  = _usuarioDRMDataAccess.Insert(u);

            new ReflectionManager().setIdInAllElements(u, "UsuarioID", id);
       
        }

        public void Update(UsuarioDRM u)
        {
            _usuarioDRMDataAccess.Update(u);
        }

        public UsuarioDRM Get(string username)
        {
            return _usuarioDRMDataAccess.GetUsuario(username);
        }

        public UsuarioDRM GetById(int id)
        {
            return _usuarioDRMDataAccess.GetById(id);
        }

        public void Delete(UsuarioDRM usuario)
        {
            int rowsAffected = this._usuarioDRMDataAccess.Delete(usuario);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }

        public void CredencialesEnviadas(string username)
        {
            _usuarioDRMDataAccess.CredencialesEnviadas(username);
        }
    }
}
