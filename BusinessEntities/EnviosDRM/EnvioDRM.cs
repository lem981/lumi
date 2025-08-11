using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;

namespace Lumini.BusinessEntities.EnviosDRM
{
    public class EnvioDRM : EnvioEntityDRM
    {
        public int IdEnvio { get; private set; }
        public List<DestinatarioDRM> Destinatarios { get; set; }
        public List<MaterialDRM> MaterialAdjuntos { get; set; }
        public List<MaterialDRM> Materiales { get; set; }
        public long PesoZip { get; set; }
        public bool isPublishing { get;  set; }
        

        private DateTime? _fechaCreacion;
        public DateTime? FechaCreacion
        {
            get
            {
                return _fechaCreacion;
            }
            set
            {
                if (value != _fechaCreacion)
                {
                    _fechaCreacion = value;
                    this.SetModified();
                }
            }
        }

        private int _idEstado;
        public int IdEstado
        {
            get
            {
                return _idEstado;
            }
            set
            {
                if (value != _idEstado)
                {
                    _idEstado = value;
                    this.SetModified();
                }
            }
        }

        private DateTime _fechaEstado;
        public DateTime FechaEstado
        {
            get
            {
                return _fechaEstado;
            }
            set
            {
                if (value != _fechaEstado)
                {
                    _fechaEstado = value;
                    this.SetModified();
                }
            }
        }
        public EstadoDRM estado { get; set; }

     

 
        private string _motivoUltimoRechazo;
        public string MotivoUltimoRechazo
        {
            get
            {
                return _motivoUltimoRechazo;
            }
            set
            {
                if (value != _motivoUltimoRechazo)
                {
                    _motivoUltimoRechazo = value;
                    this.SetModified();
                }
            }
        }

        private string _usuarioCreacion;
        public string UsuarioCreacion
        {
            get
            {
                return _usuarioCreacion;
            }
            set
            {
                if (value != _usuarioCreacion)
                {
                    _usuarioCreacion = value;
                    this.SetModified();
                }
            }
        }

        private string _usuarioModificacion;
        public string UsuarioModificacion
        {
            get
            {
                return _usuarioModificacion;
            }
            set
            {
                if (value != _usuarioModificacion)
                {
                    _usuarioModificacion = value;
                    this.SetModified();
                }
            }
        }

        private string _usuario;
        public string Usuario
        {
            get
            {
                return _usuario;
            }
            set
            {
                if (value != _usuario)
                {
                    _usuario = value;
                    this.SetModified();
                }
            }
        }

        private string _linkFrontEnd;
        public string LinkFrontEnd
        {
            get
            {
                return _linkFrontEnd;
            }
            set
            {
                if (value != _linkFrontEnd)
                {
                    _linkFrontEnd = value;
                    this.SetModified();
                }
            }
        }

        private int _versionCarpeta;
        public int VersionCarpeta
        {
            get
            {
                return _versionCarpeta;
            }
            set
            {
                if (value != _versionCarpeta)
                {
                    _versionCarpeta = value;
                    this.SetModified();
                }
            }
        }

        private bool _campusvirtual;
        public bool CampusVirtual
        {
            get
            {
                return _campusvirtual;
            }
            set
            {
                if (value != _campusvirtual)
                {
                    _campusvirtual = value;
                    this.SetModified();
                }
            }
        }

        public int EstadoAnterior { get; set; }
       
        public DateTime FechaEnviado { get; set; }

        private string _descripcion;
        public string Descripcion
        {
            get
            {
                return _descripcion;
            }
            set
            {
                if (value != _descripcion)
                {
                    _descripcion = value;
                    this.SetModified();
                }
            }
        }

        private DateTime _fachacaducidad;
        public DateTime FechaCaducidad
        {
            get
            {
                return _fachacaducidad;
            }
            set
            {
                if (value != _fachacaducidad)
                {
                    _fachacaducidad = value;
                    this.SetModified();
                }
            }
        }

        private int _copias;
        public int Copias
        {
            get
            {
                return _copias;
            }
            set
            {
                if (value != _copias)
                {
                    _copias = value;
                    this.SetModified();
                }
            }
        }

        public EnvioDRM() 
        {
            // si id == -1 entonces el registro es nuevo
            IdEnvio = -1;
            this.Modified = false;
            estado = new EstadoDRM();
            IdEstado = estado.IdEstado;
          
            Destinatarios       = new List<DestinatarioDRM>();
            MaterialAdjuntos    = new List<MaterialDRM>();
            Materiales      = new List<MaterialDRM>();
            FechaEstado     = DateTime.Now;
            FechaCreacion   = DateTime.Now;
            Descripcion     = String.Empty;
            Copias          = 0;
            FechaCaducidad  = DateTime.Now;
            //GestionesDeCambio = new List<GestionDeCambio>();
            VersionCarpeta = 0;
        }


    }

}
