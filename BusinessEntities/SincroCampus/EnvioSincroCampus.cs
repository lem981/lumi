using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.SincroCampus
{
    public class EnvioSincroCampus
    {
        public int IdEnvio { get; set; }
        public int IdModulo { get; set; }
        public string Modulo { get; set; }
        public int IdMateria { get; set; }
        public string Materia { get; set; }
        public int IdEdicion { get; set; }
        public string Edicion { get; set; }
        public int IdPrograma { get; set; }
        public string Programa { get; set; }
        public int IdEstado { get; set; }
        public int IdLineaPrograma { get; set; }
        public string LineaPrograma { get; set; }
        public int IdTipoPrograma { get; set; }
        public string TipoPrograma { get; set; }
        public int VersionCarpeta { get; set; }
        public string FEM { get; set; }
        public DateTime FechaEnviado { get; set; }
        public List<BloqueSincroCampus> Bloques { get; set; }
        public string UrlAulaVirtual { get; set; }
        public string PasswordAulaVirtual { get; set; }
    }
}
