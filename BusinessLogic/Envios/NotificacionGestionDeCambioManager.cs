using System;
using Lumini.DataAccess.Envios;
using System.Data;

namespace Lumini.BusinessLogic.Envios
{
    /// <summary>
    /// 
    /// </summary>
    public class NotificacionGestionDeCambioManager
    {
        private static readonly NotificacionGestionDeCambioDataAccess NotificacionDataAccess = new NotificacionGestionDeCambioDataAccess();

        /// <summary>
        /// Obtiene el mail con las Gestiones de Cambio para la fecha indicada, según Programa, Modulo, Materia.
        /// </summary>
        /// <param name="idPrograma">Id del programa en Siplac.</param>
        /// <param name="idModulo">Id del módulo en Siplac.</param>
        /// <param name="idMateria">Id de la materia en Siplac.</param>
        /// <param name="fechaNotificacion">Fecha de las Gestiones de Cambio.</param>
        /// <returns></returns>
        public DataSet ObtenerNotificacionGestionDeCambio(int idPrograma, int idModulo, int idMateria, DateTime fechaNotificacion)
        {
            return NotificacionDataAccess.ObtenerNotificacionGestionDeCambio(idPrograma, idModulo, idMateria, fechaNotificacion);
        }
    }
}
