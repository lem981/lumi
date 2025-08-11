using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.Envios
{
    public class NotificarDestinatario
    {
        public int Id { get; private set; }
        public string TipoDocumento { get; set; }
        public string Documento { get; set; }
        public int IdEnvio { get; set; }
        public bool Enviado { get; set; }
        public string Email { get; set; }
        public DateTime FechaAlta { get; set; }
        public DateTime? FechaEnvio { get; set; }
    }
}
