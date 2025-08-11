using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Lumini.BPM;
using Lumini.DataAccess;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Log;
using Lumini.BusinessLogic.Enumeraciones;

namespace Lumini.WebServices.Logic
{
    class CombioEstadoLogic
    {
        /// <summary>
        /// Actualiza el campo estado id del materialAcademico
        /// </summary>
        /// <param name="idMaterialAcademico"></param>
        /// <param name="estado"></param>
        public static void CambiarEstado(int idMaterialAcademico, EnumEstadosDeProcesos.Estados estado)
        {
            try
            {
                (new CambiarEstadoDataAccess()).CambiarEstado(idMaterialAcademico, estado);
                Notificacion.Notificar(idMaterialAcademico);
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("idMaterial:{0} <br>{1}",idMaterialAcademico.ToString(),ex.Message), Procesos.BPM_CambioEstado, Modulos.WebServices_BPM);
                throw ex;
            }
        }
    }
}
