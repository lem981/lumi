using System;

namespace Lumini.BusinessEntities.SincroCampus
{
    [Serializable]
    public class ProfesorSincroCampus
    {
        public int IdProfesor { get; set; }
        public int IdSiplac { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Titulo { get; set; }
        public bool EsNuevo { get; set; }
        public string Dedicacion { get; set; }
    }
}
