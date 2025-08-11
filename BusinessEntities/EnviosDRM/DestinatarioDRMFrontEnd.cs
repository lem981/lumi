using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace Lumini.BusinessEntities.EnviosDRM
{   
    [Serializable()]
    public class DestinatarioDRMFrontEnd 
    {

        public UsuarioDRMFrontEnd Usuario { get; set; }
        public UsuarioIAEPublishing UsuarioPublishing { get; set; }
        public int IdDestinatario { get; set; }
        public int IdUsuario { get;  set; }
        public int IdEnvio { get; set; }
        public bool EnEliminacion { get; set; }
        public bool InformacionCredenciales { get; set; }
        public bool EliminarCredenciales { get; set; }
        public bool EmailVerificado { get; set; }
        public bool Activo { get; set; }
        public bool enviado { get; set; }
        public string Institucion { get; set; }
        public string ParaUso { get; set; }
        public int IdUsuarioPublishing { get; set; }

        public DestinatarioDRMFrontEnd() {

            IdDestinatario  = -1;
            Usuario         = new UsuarioDRMFrontEnd();
            IdUsuario           = Usuario.UsuarioID;
            UsuarioPublishing   = new UsuarioIAEPublishing();
            IdUsuarioPublishing = UsuarioPublishing.Id;
        }

    }
}
