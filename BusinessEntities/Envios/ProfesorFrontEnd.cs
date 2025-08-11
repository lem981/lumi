using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.Envios
{
    [Serializable()]
    public class ProfesorFrontEnd
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Titulo { get; set; }
        public string Dedicacion { get; set; }
        public bool EsNuevo { get; set; }
        public DateTime FechaAlta { get; set; }
        public int IdProfesor { get; set; }
        public string IDurl { get; set; }
    }
}
