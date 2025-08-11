using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;


namespace Lumini.BusinessLogic
{
    public class MaterialAcademicoListaPrecioManager:BusinessLogicComponent 
    {
        /// <summary>
        /// Retorna el MaterialAcademico_ListaPrecio por el id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public MaterialAcademico_ListaPrecios Get(int id)
        {
            return (new MaterialAcademicoListaPrecioDataAccess()).Get(id);
        }
    }
}
