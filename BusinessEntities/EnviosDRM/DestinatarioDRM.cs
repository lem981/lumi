using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace Lumini.BusinessEntities.EnviosDRM
{   
    [Serializable()]
    public class DestinatarioDRM : EnvioEntityDRM
    {

        public UsuarioDRM Usuario { get; set; }
        public UsuarioIAEPublishing UsuarioPublishing { get; set; }

        private int _idDestinatario;

        public int IdDestinatario
        {
            get
            {
                return _idDestinatario;
            }
            set
            {
                if (value != _idDestinatario)
                {
                    _idDestinatario = value;
                    this.SetModified();
                }
            }
        }

        public string Institucion { get; set; }
        public string ParaUso { get; set; }
        public int IdUsuarioPublishing { get; set; }
        public int IdUsuario { get; private set; }
        public int IdEnvio { get;private set; }
        public bool EnEliminacion { get; set; }
        public bool InformacionCredenciales { get; set; }
        public bool EliminarCredenciales { get; set; }

        private bool _verificado;
        public bool EmailVerificado
        {
            get
            {
                return _verificado;
            }
            set
            {
                _verificado = value;
            }
        }
        
        private bool _activo;
        public bool Activo
        {
            get
            {
                return _activo;
            }
            set
            {
                if (value != _activo)
                {
                    _activo = value;
                    this.SetModified();
                }
            }
        }

        private bool _enviado;
        public bool enviado
        {
            get
            {
                return _enviado;
            }
            set
            {
                if (value != _enviado)
                {
                    _enviado = value;
                    this.SetModified();
                }
            }
        }

       
        public bool Guardado{ get; protected set; }

        public void SetGuardado()
        {
            this.Guardado = true;
        }

        public DestinatarioDRM() {

            IdDestinatario = -1;
            this.Modified = false;
         

            Usuario = new UsuarioDRM();
            IdUsuario = Usuario.UsuarioID;

            UsuarioPublishing   = new UsuarioIAEPublishing();
            IdUsuarioPublishing = UsuarioPublishing.Id;
        }

    }
}
