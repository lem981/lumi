using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
    public class CambiarEstadoDataAccess
    {
        /// <summary>
        /// Cambio el estado del materialacademico en la db
        /// </summary>
        /// <param name="idMaterialAcademico"></param>
        /// <param name="idEstado"></param>
        public void CambiarEstado(object idMaterialAcademico, object idEstado)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("CambiarEstado_sp", (int)idMaterialAcademico, (int)idEstado);
        }
    }
}
