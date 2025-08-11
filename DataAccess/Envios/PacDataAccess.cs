using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using Lumini.DataAccess.PAC_Ws;

namespace Lumini.DataAccess.Envios
{
    public class PacDataAccess
    {
        private ServiciosWebClient PACWs = new PAC_Ws.ServiciosWebClient();

        public EdicionPAC ProgramaActivo(string IdPeriodoEdicion)
        {
            return PACWs.GetEdicionPacByIdPac(IdPeriodoEdicion);
        }

        public int ObtenerIDPAC(int IdPrograma)
        {
            return PACWs.ObtenerIdPAC(IdPrograma.ToString(), PAC_Ws.ServiciosExternos.SIPLAC, "PeriodoEdicion");
        }

        public PeriodoEdicionPAC ObtenerPeriodoEdicionByID(int IdPAC)
        {
            return PACWs.ObtenerPeriodoEdicionByID(IdPAC);
        }

        /// <summary>
        /// Obtiene el Id que le corresponde al profesor en la aplicación IAEBackend.
        /// </summary>
        /// <param name="idProfesor">Id del profesor en Siplac</param>
        /// <returns>Id del profeor en IAEBackend</returns>
        public string ObtenerIdProfesorBackend(int idProfesor)
        {
            var idPac = PACWs.ObtenerIdPAC(idProfesor.ToString(), ServiciosExternos.SIPLAC, "Persona");
            var idBackend = PACWs.ObtenerIdExternoByIdInterno(idPac, ServiciosExternos.IAEBACKEND, "Persona");

            return idBackend;
        }

        public EdicionesFinalizadas[] ObtenerEdicionesFinalizadas(int ultimosMeses)
        {
            return PACWs.GetEdicionesFinalizadas(ultimosMeses);
        }
    }
}
