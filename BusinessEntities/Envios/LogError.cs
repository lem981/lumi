using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.Envios
{
    public class LogError
    {
        public enum TipoError 
        { 
           DESTINATARIO,
            EXCEPCION
        }

        public DateTime Fecha { get; set; }
        public string MensajeError { get; set; }
        public string StackTrace { get; set; }
        public int TipoExcepcion { get; set; }
        public string Mail { get; set; }
        public int IdEnvio { get; set; }
        public string Documento { get; set; }
        public string TipoDocumento { get; set; }
        public string ADNickName { get; set; }
        public string Programa { get; set; }
        public string Modulo { get; set; }
        

    }
}
