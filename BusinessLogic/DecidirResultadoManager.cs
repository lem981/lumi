using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
    /// <summary>
    /// Decidir Resultado Manager
    /// </summary>
    public class DecidirResultadoManager
    {
        /// <summary>
        /// Retorna el objeto DecidirResultado correspondiente al id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public DecidirResultado get(int id)
        {
            return (new DecidirResultadoDataAccess()).Get(id);
        }

        /// <summary>
        /// Retorna el objeto DecidirResultado correspondiente al número de operación
        /// </summary>
        /// <param name="nroOperacion"></param>
        /// <returns></returns>
        public DecidirResultado GetNroOperacion(int nroOperacion)
        {
            return (new DecidirResultadoDataAccess()).GetNroOperacion(nroOperacion);
        }

        /// <summary>
        /// Retorna la lista de objetos DecidirResultado
        /// </summary>
        /// <returns></returns>
        public List<DecidirResultado> GetList()
        {
            return (new DecidirResultadoDataAccess()).GetList();
        }

        /// <summary>
        /// Persiste los datos en la db
        /// </summary>
        /// <param name="dObject"></param>
        public void Insert(DecidirResultado dObject)
        {
            (new DecidirResultadoDataAccess()).Insert(dObject);
        }

    }
}
