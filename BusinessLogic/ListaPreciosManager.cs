using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
    public class ListaPreciosManager
    {
        /// <summary>
        /// Retorno el dataset con la lista de precios
        /// </summary>
        /// <returns></returns>
        public DataSet ListaPreciosDs(bool permitirEdicion)
        {
            return (new ListaPreciosDataAccess()).ListaPreciosGetDs(permitirEdicion);
        }

        /// <summary>
        /// Retorna los materiales con excepciones con el tipo de material
        /// seleccionado
        /// </summary>
        /// <param name="idTipoMaterial"></param>
        /// <returns></returns>
        public DataSet ListaPreciosExcepciones(int idTipoMaterial)
        {
            return (new ListaPreciosDataAccess()).ListaPreciosExcepciones(idTipoMaterial);
        }
    }
}
