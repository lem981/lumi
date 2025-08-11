using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace Lumini.BusinessEntities.Envios
{
    public class LogDescargas
    {
        public int IdEnvio { get; set; }
        public int idPrograma { get; set; }
        public int IdModulo { get; set; }
        public DateTime? FechaBloque { get; set; }
        public DateTime? FechaGrilla { get; set; }
        public int? IdBloque { get; set; }
        public int? IdMaterial { get; set; }
        public DateTime FechaDescarga { get; set; }
        public string Usuario { get; set; }
        public int VersionCarpeta { get; set; }
    }
}
