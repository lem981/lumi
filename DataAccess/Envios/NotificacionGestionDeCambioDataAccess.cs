using System;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;

namespace Lumini.DataAccess.Envios
{
    /// <summary>
    /// 
    /// </summary>
    public class NotificacionGestionDeCambioDataAccess
    {
        /// <summary>
        /// Obtiene el mail con las Gestiones de Cambio para la fecha indicada, según Programa, Modulo, Materia.
        /// </summary>
        /// <param name="idPrograma">Id del programa en Siplac.</param>
        /// <param name="idModulo">Id del módulo en Siplac.</param>
        /// <param name="idMateria">Id de la materia en Siplac.</param>
        /// <param name="fechaNotificacion">Fecha de las Gestiones de Cambio.</param>
        /// <returns>Retorna la notificación de Gestiones de Cambios para el programa indicado.</returns>
        public DataSet ObtenerNotificacionGestionDeCambio(int idPrograma, int idModulo, int idMateria, DateTime fechaNotificacion)
        {
            var db = DatabaseFactory.CreateDatabase();
            DataSet result = new DataSet();
            using (DataSet dset = db.ExecuteDataSet("GestionDeCambio_GetBody_sp", idPrograma, idModulo, idMateria, fechaNotificacion))
            {
                result = dset;
            }
            return result;
        }
    }
}
