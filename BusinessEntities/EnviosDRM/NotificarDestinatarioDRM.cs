using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.EnviosDRM
{
    public class NotificarDestinatarioDRM
    {
        public int Id { get; private set; }
        public int IdDestinatario { get; set; }
        public bool Enviado { get; set; }
        public string Email { get; set; }
        public DateTime FechaAlta { get; set; }
        public DateTime? FechaEnvio { get; set; }
    }
}
