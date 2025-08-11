using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;


namespace Lumini.DataAccess
{
    public class ListaPreciosDataAccess: DataAccessComponent
    {
        /// <summary>
        /// Retorna la lista de precios
        /// </summary>
        /// <returns></returns>
        public DataSet ListaPreciosGetDs(bool permitirEdicion)
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("SP_ListaPrecios_Get_SP",permitirEdicion);
        }

        /// <summary>
        /// Retorna los materiales con excepciones para el tipo 
        /// de material seleccionado
        /// </summary>
        /// <param name="idTipoMaterial"></param>
        /// <returns></returns>
        public DataSet ListaPreciosExcepciones(int idTipoMaterial)
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("ListaPreciosExcepciones_Get_SP", idTipoMaterial);
        }
    }
}
