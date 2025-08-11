using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;

namespace FrontEndDRM.Entities
{

    public class DestinatarioDRMFrontEnd : EnvioEntityDRMFrontEnd
    {

        public UsuarioDRMFrontEnd Usuario { get; set; }
        public UsuarioIAEPublishingFrontEnd UsuarioPublishing { get; set; }
        public int IdDestinatario { get; set; }
        public int IdUsuario { get; set; }
        public int IdUsuarioPublishing { get; set; }
        public int IdEnvio { get; set; }
        public bool EnEliminacion { get; set; }
        public bool InformacionCredenciales { get; set; }
        public bool EliminarCredenciales { get; set; }
        public bool EmailVerificado { get; set; }
        public bool Activo { get; set; }
        public bool enviado { get; set; }
        public bool Guardado { get; protected set; }
        public void SetGuardado()
        {
            this.Guardado = true;
        }

        public DestinatarioDRMFrontEnd()
        {

            IdDestinatario = -1;
            this.Modified = false;

            Usuario = new UsuarioDRMFrontEnd();
            IdUsuario = Usuario.UsuarioID;

            UsuarioPublishing = new UsuarioIAEPublishingFrontEnd();
            IdUsuarioPublishing = UsuarioPublishing.Id;
        }
    }
}
