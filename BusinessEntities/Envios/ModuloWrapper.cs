using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.Envios
{
    public class ModuloWrapper
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaFIM { get; set; }
        public DateTime FechaFEM { get; set; }
        public string DataValue { get; set; }
    }
}
