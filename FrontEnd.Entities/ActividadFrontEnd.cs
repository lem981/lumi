using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FrontEnd.Entities
{
    [Serializable()]
    public class ActividadFrontEnd
    {
        public int IdActividad { get; set; }
        public int IdBloque { get; set; }
        public int IdEnvio { get; set; }
        public List<MaterialFrontEnd> Materiales;
        public DateTime FechaAlta { get; set; }
        public string Horario { get; set; }
        public string Titulo { get; set; }
        public bool EsNueva { get; set; }
        public ActividadFrontEnd()
        {
            Materiales = new List<MaterialFrontEnd>();
        }
    }
}
