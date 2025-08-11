using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities
{
    /// <summary>
    /// Notificaciones Entity
    /// </summary>
    public class Notificaciones
    {
        int _id;
        Guid _idDRM;
        DateTime _fechaAlta;
        DateTime? _fechaEnvio;
        bool _enviado;
        string _email_Recupero_password;
        bool _actualizarOPN;

        /// <summary>
        /// Retorna o asigna el atributo id
        /// </summary>
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo idDRM
        /// </summary>
        public Guid Id_DRM
        {
            get { return _idDRM; }
            set { _idDRM = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo FehcaAlta
        /// </summary>
        public DateTime FechaAlta
        {
            get { return _fechaAlta; }
            set { _fechaAlta = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo fechaEnvio
        /// </summary>
        public DateTime? FechaEnvio
        {
            get { return _fechaEnvio; }
            set { _fechaEnvio = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo enviado
        /// </summary>
        public bool Enviado
        {
            get { return _enviado; }
            set { _enviado = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo Email_RecuperoPassword
        /// </summary>
        public string Email_Recupero_Password
        {
            get { return (_email_Recupero_password==null)?string.Empty:_email_Recupero_password; }
            set { _email_Recupero_password = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo ActualizarOPN
        /// </summary>
        public bool ActualizarOPN
        {
            get { return _actualizarOPN; }
            set { _actualizarOPN = value; }
        }
    }
}
