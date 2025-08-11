using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using Lumini.DataAccess.Envios;

namespace Lumini.BusinessLogic.Envios
{
    public class EnvioFrontEndManager
    {

        EnvioFrontEndDataAccess _envioDestintarioDataAccess = new EnvioFrontEndDataAccess();

        public List<Option> GetProgramas(Destinatario destinatario)
        {
            return _envioDestintarioDataAccess.GetProgramas(destinatario);
        }

        public List<Option> GetProgramasEnCalidad(Destinatario destinatario)
        {
            return _envioDestintarioDataAccess.GetProgramasEnCalidad(destinatario);
        }

        public List<Option> GetModulos(Destinatario destinatario, int idPrograma)
        {
            return _envioDestintarioDataAccess.GetModulos(destinatario,idPrograma);
        }

        public List<Option> GetMaterias(Destinatario destinatario, int idPrograma, int idModulo)
        {
            return _envioDestintarioDataAccess.GetMaterias(destinatario, idPrograma, idModulo);
        }

        public List<Option> GetModulosEnCalidad(Destinatario destinatario, int idPrograma)
        {
            return _envioDestintarioDataAccess.GetModulosEnCalidad(destinatario, idPrograma);
        }

        public List<Option> GetMateriasEnCalidad(Destinatario destinatario, int idPrograma, int idModulo)
        {
            return _envioDestintarioDataAccess.GetMateriasEnCalidad(destinatario, idPrograma, idModulo);
        }
    }
}
