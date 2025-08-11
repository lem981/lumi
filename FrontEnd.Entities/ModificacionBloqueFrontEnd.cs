using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FrontEnd.Entities
{
    public class ModificacionBloqueFrontEnd
    {
        public enum TipoCambioEnum
        {
            Horario,
            Aula
        };
        public int IdCambio { get;set; }
        public int IdBloque { get; set; }
        public int IdEnvio { get; set; }
        public TipoCambioEnum TipoCambio { get; set; }
        public int IdSiplac{ get; set; }
        public DateTime Fecha { get; set; }
    }
}
