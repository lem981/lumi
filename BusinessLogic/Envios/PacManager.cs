using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using Lumini.DataAccess.Envios;
using Lumini.DataAccess.PAC_Ws;

namespace Lumini.BusinessLogic.Envios
{
    public class PacManager
    {
        private PacDataAccess _pacDataAccess = new PacDataAccess();

        public bool ProgramaActivo(int IdPrograma) 
        {
            int idPAC = _pacDataAccess.ObtenerIDPAC(IdPrograma);
            PeriodoEdicionPAC periodo_edicionPAC = _pacDataAccess.ObtenerPeriodoEdicionByID(idPAC);
            if (periodo_edicionPAC != null)
            {
                EdicionPAC edicion = _pacDataAccess.ProgramaActivo(periodo_edicionPAC.EdicionId.ToString());
                if (edicion != null)
                    return edicion.EdicionActiva;
            }
            return false;
        }

        /// <summary>
        /// Devuelve una array de strings con las fechas de Inicio y Fin de un programa.
        /// </summary>
        /// <param name="idPrograma">Id del programa.</param>
        /// <returns>Array de strings, la posición 0 corresponde a la fecha de inicio mientras que la posición 1 corresponde a la fecha de fin.</returns>
        public string[] FechaInicioFinPrograma(int idPrograma)
        {
            var idPac = _pacDataAccess.ObtenerIDPAC(idPrograma);
            var periodoEdicionPac = _pacDataAccess.ObtenerPeriodoEdicionByID(idPac);

            if (periodoEdicionPac == null) return null;

            var edicion = _pacDataAccess.ProgramaActivo(periodoEdicionPac.EdicionId.ToString());

            if (edicion == null) return null;

            var result = new string[2];
            result[0] = edicion.FechaInicio.ToShortDateString();
            result[1] = edicion.FechaFin.ToShortDateString();

            return result;
        }

        public EdicionesFinalizadas[] ObtenerEdicionesFinalizadas(int ultimosMeses)
        {
            return _pacDataAccess.ObtenerEdicionesFinalizadas(ultimosMeses);
        }
    }
}
