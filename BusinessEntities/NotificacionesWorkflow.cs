using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities
{
     public  class NotificacionesWorkflow
    {
        int _idmaterial;
        DateTime _fechaNotificacion;
        string _estado;
        string _tipoNotificacion;
        int _enviado;


        /// <summary>
        /// Retorna o asigna el atributo id
        /// </summary>
        public int idmaterial
        {
            get { return _idmaterial; }
            set { _idmaterial = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo id
        /// </summary>
        public DateTime fechaNotificacion
        {
            get { return _fechaNotificacion; }
            set { _fechaNotificacion = value; }
        }


        /// <summary>
        /// Retorna o asigna el atributo id
        /// </summary>
        public string estado
        {
            get { return _estado; }
            set { _estado = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo id
        /// </summary>
        public string tipoNotificacion
        {
            get { return _tipoNotificacion; }
            set { _tipoNotificacion = value; }
        }


        /// <summary>
        /// Retorna o asigna el atributo id
        /// </summary>
        public int enviado
        {
            get { return _enviado; }
            set { _enviado = value; }
        }


    }
}