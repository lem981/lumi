using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.DataAccess.CRMMateriaWs;

namespace Lumini.DataAccess.Envios
{
    public class CrmMateriaDataAccess
    { 
        private InterfaceMateriasSoapClient crmMateriaWs = new InterfaceMateriasSoapClient();

        public Participante[] GetParticipanteByMatId(string materia, int edicion)
        {
             return crmMateriaWs.GetParticipanteByMatId(materia, edicion);
        }
    }
}
