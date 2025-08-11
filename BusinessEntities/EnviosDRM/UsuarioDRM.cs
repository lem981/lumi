using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.EnviosDRM
{
    public class UsuarioDRM : EnvioEntityDRM
    {
        public int UsuarioID { get;private set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public bool EsValido { get; set; }
        public bool CredencialesEnviadas { get; set; }

        private string _username;
        public string UserName
        {
            get
            {
                return _username;
            }
            set
            {
                if (value != _username)
                {
                    _username = value;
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
    }
}
