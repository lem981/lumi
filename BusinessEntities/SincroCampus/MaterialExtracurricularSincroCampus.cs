using System;

namespace Lumini.BusinessEntities.SincroCampus
{
    [Serializable]
    public class MaterialExtracurricularSincroCampus
    {
        public int IdEnvio { get; set; }
        public string Nombre { get; set; }
        public string ReferenciaAlDocumento { get; set; }
        public int IdPrograma { get; set; }
        public int IdModulo { get; set; }
    }
}
