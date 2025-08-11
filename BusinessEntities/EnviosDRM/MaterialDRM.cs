using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace Lumini.BusinessEntities.EnviosDRM
{
    [Serializable()]
    public class MaterialDRM : EnvioEntityDRM
    {    
        public int IdEnvio { get; private set; }
        public int IdMaterial { get; private set; }
        public DateTime FechaDeUso { get; set; }
        public string Tipo { get; set; }
        public int TipoId { get; set; }
        public string Origen{ get; set; }
        public int Copias { get; set; }
        public int IdPedidoDetalle { get; set; }

        private long _peso;
        public long Peso
        {
            get
            {
                return _peso;
            }
            set
            {
                if (value != _peso)
                {
                    _peso = value;
                    this.SetModified();
                }
            }
        }

        public string CodigoSiplac { get; set; }

        public string Codigo { get; set; }
        public string Titulo { get; set; }
        public string LinkExterno { get; set; }
        public bool IsDeletingFile { get; set; }
        private bool _enCarpeta;
        public bool EnEliminacion { get; set; }
        public bool EnAgregacion { get; set; }
        public bool EnCarpeta
        {
            get
            {
                return true ;//Siempre es true para los materiales del DRM
            }
            set
            {
                if (value != _enCarpeta )
                {
                    _enCarpeta  = value;
                    this.SetModified();
                }
            }
        }

        private bool _enviado;
        public bool Enviado
        {
            get
            {
                return _enviado;
            }
            set
            {
                if (value != _enviado)
                {
                    _enviado = value;
                    this.SetModified();
                }
            }
        }

        private string _nombreAdjunto;
        public string NombreAdjunto
        {
            get
            {
                return _nombreAdjunto;
            }
            set
            {
                if (value != _nombreAdjunto)
                {
                    _nombreAdjunto = value;
                    this.SetModified();
                }
            }
        }

        private string _linkSingleClick;
        public string LinkSingleClick
        {
            get
            {
                return _linkSingleClick;
            }
            set
            {
                if (value != _linkSingleClick)
                {
                    _linkSingleClick = value;
                    this.SetModified();
                }
            }
        }

        private string _referenciaAlDocumento;
        public string ReferenciaAlDocumento
        {
            get
            {
                return _referenciaAlDocumento;
            }
            set
            {
                if (value != _referenciaAlDocumento)
                {
                    _referenciaAlDocumento= value;
                    this.SetModified();
                }
            }
        }

        private int _idSiplac;
        public int IdSiplac
        {
            get
            {
                return _idSiplac;
            }
            set
            {
                if (value != _idSiplac)
                {
                    _idSiplac = value;
                    this.SetModified();
                }
            }
        }

        private string _adjuntoOriginal;
        public string AdjuntoOriginal
        {
            get
            {
                return _adjuntoOriginal;
            }
            set
            {
                if (value != _adjuntoOriginal)
                {
                    _adjuntoOriginal = value;
                    this.SetModified();
                }
            }
        }

        private string _comentario;
        public string Comentario
        {
            get
            {
                return _comentario;
            }
            set
            {
                if (value != _comentario)
                {
                    _comentario = value;
                    this.SetModified();
                }
            }
        }


        object _documento;
        /// <summary>
        /// Retorno o Asigna el atributo Documento
        /// </summary>
        public object Documento
        {
            get { return _documento; }
            set { _documento = value; }
        }

        public MaterialDRM()
        { 
            // si id == -1 entonces el registro es nuevo
            IdMaterial = -1;
            
        }



        public bool EnModificacionAtributo { get; set; }
    }
}
