using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities
{
    [Serializable]
    public class MaterialAcademico_ListaPrecios
    {
        int _id;
        int _idMaterialAcademico;
        int _idTipoUsuario;
        decimal _porcentaje;

        /// <summary>
        /// Retorna o Asigna el atributo _id
        /// </summary>
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo _idMaterialAcademico
        /// </summary>
        public int IdMaterialAcademico
        {
            get { return _idMaterialAcademico; }
            set { _idMaterialAcademico = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo _idTipoUsuario
        /// </summary>
        public int IdTipoUsuario
        {
            get { return _idTipoUsuario; }
            set { _idTipoUsuario = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo _porcentaje
        /// </summary>
        public decimal Porcentaje
        {
            get { return _porcentaje; }
            set { _porcentaje = value; }
        }
    }
}
