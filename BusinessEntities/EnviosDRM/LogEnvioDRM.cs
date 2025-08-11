using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace Lumini.BusinessEntities.EnviosDRM
{
    public class LogEnvioDRM
    {
        public string NombreUsuario { get; set; }
        public int IdEnvio { get; set; }
        public DateTime FechaAprobacion { get; set; }
    }
}
