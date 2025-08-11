using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.Envios
{
    [Serializable()]
    public class MaterialFrontEnd
    {
        public int IdMaterial { get; set; }
        public string Titulo { get; set; }
        public string Codigo { get; set; }
        public long Peso { get; set; }
        public string Tipo { get; set; }
        public string AdjuntoOriginal { get; set; }
        public string Link { get; set; }
        public bool Agregado { get; set; }
        public bool Eliminado { get; set; }
        public bool GestionDeCambioPendiente { get; set; }
        public string LinkSingleClick { get; set; }
        public bool EnCarpeta { get; set; }
        public string Comentario { get; set; }
    }
}
