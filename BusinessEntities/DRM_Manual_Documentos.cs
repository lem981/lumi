using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities
{
    [Serializable]
    public class DRM_Manual_Documentos
    {
        int _id;
        object _documento;
        DateTime _fechaCreacion;
        string _descipcion;

        /// <summary>
        /// Retorna o Asigna el atributo Id
        /// </summary>
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        /// <summary>
        /// Retorno o Asigna el atributo Documento
        /// </summary>
        public object Documento
        {
            get { return _documento; }
            set { _documento = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo FechaCreacion
        /// </summary>
        public DateTime FechaCreacion
        {
            get { return _fechaCreacion; }
            set { _fechaCreacion = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo Descripcion
        /// </summary>
        public string Descripcion
        {
            get { return _descipcion; }
            set { _descipcion = value; }
        }
    }
}
