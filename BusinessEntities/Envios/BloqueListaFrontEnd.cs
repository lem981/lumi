using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.Envios
{
    [Serializable()]
    public class BloqueListaFrontEnd
    {
        public List<BloqueFrontEnd> Bloques;
        public DateTime FechaInicial { get; set; }
        public DateTime FechaFinal { get; set; }
        public string Link { get; set; }
        public string MaterialExtracurricular { get; set; }
        public string LinkMaterialExtracurricular { get; set; }
        public string LinkOneDrive { get; set; }

        public BloqueListaFrontEnd()
        {
            Bloques = new List<BloqueFrontEnd>();
        }
    }
}
