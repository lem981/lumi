using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
    public class TipoMaterial_ListaPreciosManager : BusinessLogicComponent
    {
        public List<TipoMaterial_ListaPrecio> List(int idTipoMaterial)
        {
            return (new TipoMaterial_ListaPrecioDataAccess()).List(idTipoMaterial);
        }

        public void Save(TipoMaterial_ListaPrecio objec)
        {
            (new TipoMaterial_ListaPrecioDataAccess()).Save(objec.IdTipoMaterial, objec.IdTipoUsuario, objec.PrecioUSD);
        }
    }
}
