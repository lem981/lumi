using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.Envios
{
    public class NotificacionOperativa
    {
        public int Id { get; private set; }
        public int IdEnvio { get; set; }
        public int IdDestinatario { get; set; }
        public DateTime FechaAlta { get; set; }
        public DateTime? FechaUltimaNotificacion { get; set; }
        public string BodyMail { get; set; }
        public bool ExisteAD { get; set; }
        public bool PasswordValida { get; set; }
        public bool MailValido { get; set; }
        public bool DestinatariosValidos { get; set; }
        public bool Activa { get; set; }
    }
}
