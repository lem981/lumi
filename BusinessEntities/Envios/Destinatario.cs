using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace Lumini.BusinessEntities.Envios
{   
    [Serializable()]
    public class Destinatario : EnvioEntity
    {
        private string _password;
        public string Password {
            get
            {
                return _password;
            }
            set
            {
                if (value != _password)
                {
                    _password = value;
                    this.SetModified();
                }
            }        
        }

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

        private string _tipoDocumento;
        public string TipoDocumento
        {
            get
            {
                return _tipoDocumento;
            }
            set
            {
                if (value != _tipoDocumento)
                {
                    _tipoDocumento = value;
                    this.SetModified();
                }
            }
        }

        private string _documento;
        public string Documento {
            get
            {
                return _documento;
            }
            set
            {
                if (value != _documento)
                {
                    _documento = value;
                    this.SetModified();
                }
            }
        }



        public int IdEnvio { get;private set; }
        public bool EnEliminacion { get; set; }
        public bool InformacionCredenciales { get; set; }
        public bool EliminarCredenciales { get; set; }
        private string _idSiebel;
        public string IdSiebel
        {
            get
            {
                return _idSiebel;
            }
            set
            {
                if (value != _idSiebel)
                {
                    _idSiebel = value;
                    this.SetModified();
                }
            }
        }

        private string _adNickName;
        public string ADNickName { 
            get
            {
                return _adNickName;
            }
            set
            {
                if (value != _adNickName)
                {
                    _adNickName = value;
                    this.SetModified();
                }
            } 
        }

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
        private string _eMail;
        public string EMail
        {
            get
            {
                return _eMail;
            }
            set
            {
                if (value != _eMail)
                {
                    _eMail = value;
                    this.SetModified();
                }
            }
        }

        private string _apellido;
        public string Apellido
        {
            get
            {
                return _apellido;
            }
            set
            {
                if (value != _apellido)
                {
                    _apellido = value;
                    this.SetModified();
                }
            }
        }

        private string _nombre;
        public string Nombre
        {
            get
            {
                return _nombre;
            }
            set
            {
                if (value != _nombre)
                {
                    _nombre = value;
                    this.SetModified();
                }
            }
        }

        private string _segundoNombre;
        public string SegundoNombre
        {
            get
            {
                return _segundoNombre;
            }
            set
            {
                if (value != _segundoNombre)
                {
                    _segundoNombre = value;
                    this.SetModified();
                }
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

        private bool _esOrigenCRM;
        public bool EsOrigenCRM
        {
            get
            {
                return _esOrigenCRM;
            }
            set
            {
                if (value != _esOrigenCRM)
                {
                    _esOrigenCRM = value;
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

        private bool _excluido;
        public bool Excluido
        {
            get
            {
                return _excluido;
            }
            set
            {
                _excluido = value;
            }
        }

        private string _equipo;
        public string Equipo
        {
            get
            {
                return _equipo;
            }
            set
            {
                if (value != _equipo)
                {
                    _equipo = value;
                    this.SetModified();
                }
            }
        }

        public Destinatario() {
            Documento = String.Empty;
        }

    }
}
