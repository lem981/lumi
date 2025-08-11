using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FrontEndDRM.Entities
{
    [Serializable()]
    public class MaterialDRMFrontEnd
    {
        public int IdEnvio { get; private set; }
        public int IdMaterial { get; private set; }
        public DateTime FechaDeUso { get; set; }
        public string Tipo { get; set; }
        public int TipoId { get; set; }
        public string Origen { get; set; }
        public long Peso { get; set; }
        public string CodigoSiplac { get; set; }
        public string Codigo { get; set; }
        public string Titulo { get; set; }
        public string LinkExterno { get; set; }
        public bool IsDeletingFile { get; set; }
        public bool EnEliminacion { get; set; }
        public bool EnAgregacion { get; set; }
        public bool EnCarpeta { get; set; }
        public bool Enviado { get; set; }
        public string NombreAdjunto { get; set; }
        public string LinkSingleClick { get; set; }
        public string ReferenciaAlDocumento { get; set; }
        public int IdSiplac { get; set; }
        public string AdjuntoOriginal { get; set; }
        public string Comentario { get; set; }
        public object Documento { get; set; }
        public bool EnModificacionAtributo { get; set; }
        public int IdPedidoDetalle { get; set; }
        public int Copias { get; set; }
    }
}
