using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities
{
    [Serializable]
    public class UsuarioCPGD
    {
        int _id;
        int _anio;
        string _nombre;
        string _apellido;
        string _loggin;
        string _programa;
        string _email;

        /// <summary>
        /// Retorna o Asigna el atributo Id
        /// </summary>
        public int id
        {
            get { return _id; }
            set { _id = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo Anio
        /// </summary>
        public int Anio
        {
            get { return _anio; }
            set { _anio = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo Nombre
        /// </summary>
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo Apellido
        /// </summary>
        public string Apellido
        {
            get { return _apellido; }
            set { _apellido = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo Login
        /// </summary>
        public string Login
        {
            get { return _loggin; }
            set { _loggin = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo Programa
        /// </summary>
        public string Programa
        {
            get { return _programa; }
            set { _programa = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo Email
        /// </summary>
        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }
    }
}
