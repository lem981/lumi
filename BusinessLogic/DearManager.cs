using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
    public class DearManager : BusinessLogicComponent
    {
        /// <summary>
        /// Retorna el objecto correspondiente al id
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public Dear Get(int Id)
        {
            return (new DearDataAccess()).Get(Id);
        }

        /// <summary>
        /// Retorna el listado de objetos
        /// </summary>
        /// <returns></returns>
        public List<Dear> GetList()
        {
            return (new DearDataAccess()).GetList();
        }

        /// <summary>
        /// Persiste el objeto
        /// </summary>
        /// <param name="dear"></param>
        public void Insert(Dear dear)
        {
            (new DearDataAccess()).Insert(dear);
        }

        /// <summary>
        /// Actualiza el objeto peristente
        /// </summary>
        /// <param name="dear"></param>
        public void Update(Dear dear)
        {
            (new DearDataAccess()).Update(dear);
        }

        /// <summary>
        /// Elinina el objeto Persistente
        /// </summary>
        /// <param name="dear"></param>
        public void Delete(Dear dear)
        {
            (new DearDataAccess()).Delete(dear);
        }

    }
}
