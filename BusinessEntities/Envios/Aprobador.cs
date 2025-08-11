using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace Lumini.BusinessEntities.Envios
{
    public class Aprobador
    {
        public int IdAprobador { get; set; }
        public string Apellido { get; set; }
        public string Nombre { get; set; }
        public string EMail { get; set; }
    }

}