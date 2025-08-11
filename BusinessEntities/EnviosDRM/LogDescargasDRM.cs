using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace Lumini.BusinessEntities.EnviosDRM
{
    public class LogDescargasDRM
    {
        public int IdEnvio { get; set; }  
        public int? IdMaterial { get; set; }
        public DateTime FechaDescarga { get; set; }
        public string Usuario { get; set; }
    }
}
