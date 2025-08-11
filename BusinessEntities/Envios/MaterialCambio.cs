using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.Envios
{
    public class MaterialCambio:EnvioEntity
    {
        public int IdMaterialCambio { get; private set; }
        public int IdGestionDeCambio { get; set; }
        public int IdSiplac { get; set; }
        public int IdMaterial { get; set; }
        public int IdActividad { get; set; }
        public int IdBloque { get; set; }
        public int IdEnvio { get; set; }
        public string AdjuntoOriginal { get; set; }
        public string LinkSingleClick { get; set; }
        public string Titulo { get; set; }
        public bool Agregado { get; set; }
        public bool Eliminado { get; set; }
        public bool AtributoModificado { get; set; }
        public DateTime FechaCreacion { get; set; }
        public bool EnCarpeta { get; set; }
    }
}
