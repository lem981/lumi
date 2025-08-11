using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace Lumini.BusinessEntities.EnviosDRM
{
    public class MaterialAdjuntoDRM : EnvioEntityDRM
    {

        int _id;
        public int _idenvio;
        DateTime _fechaCreacion;
        object _documento;
        private string _nombre;

        /// <summary>
        /// Retorna o Asigna el atributo Id
        /// </summary>
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo IdEnvio
        /// </summary>
        public int IdEnvio
        {
            get { return _idenvio; }
            set { _idenvio = value; }
        }

        /// <summary>
        /// Retorno o Asigna el atributo Documento
        /// </summary>
        public object Documento
        {
            get { return _documento; }
            set { _documento = value; }
        }

      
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

        /// <summary>
        /// Retorna o Asigna el atributo FechaCreacion
        /// </summary>
        public DateTime FechaCreacion
        {
            get { return _fechaCreacion; }
            set { _fechaCreacion = value; }
        }

        public bool esEnvioNuevo{ get; set; }

        public MaterialAdjuntoDRM()
        {

        }
    }
}