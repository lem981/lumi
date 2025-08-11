using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessLogic.Enumeraciones
{
    /// <summary>
    /// Enumera los estados
    /// </summary>
    public class EnumEstadosDeProcesos
    {
        /// <summary>
        /// Estados
        /// </summary>
        public enum Estados
        {
            Sin_Estado = 0,
            Borrador = 1,
            Verificar = 2,
            Revisar = 3,
            Publicado_Interior = 4,
            Publicado = 5,
            Registrar = 6
        }

        public enum AmbitoPublicacion
        { 
            Publicado = 5,
            PublicadoInterior = 4,
            Registrar = 6
        }
    }
}
