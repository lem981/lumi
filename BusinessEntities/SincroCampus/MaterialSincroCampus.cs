using System;

namespace Lumini.BusinessEntities.SincroCampus
{
    [Serializable]
    public class MaterialSincroCampus
    {
        public int IdMaterial { get; set; }
        public int IdSiplac { get; set; }
        public string Titulo { get; set; }
        public string Codigo { get; set; }
        public string Origen { get; set; }
        public long Peso { get; set; }
        public string Tipo { get; set; }
        public bool Agregado { get; set; }
        public bool Eliminado { get; set; }
        public bool GestionDeCambioPendiente { get; set; }
        public string LinkSingleClick { get; set; }
        public bool EnCarpeta { get; set; }
        public string Comentario { get; set; }
        public string TituloArchivo { get; set; }
        public string PathArchivo { get; set; }
    }
}
