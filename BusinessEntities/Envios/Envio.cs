using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;

namespace Lumini.BusinessEntities.Envios
{
    public class Envio : EnvioEntity
    {
        public int IdEnvio { get; private set; }
        public List<Bloque> Bloques{ get; set; }
        public List<Destinatario> Destinatarios { get; set; }
        public List<GestionDeCambio> GestionesDeCambio { get; set; }

        public List<Equipo> Equipos { get; set; }

        public bool GestionDeCambioPendiente 
        { 
            get
            {
                return GestionesDeCambio.Any( gc => ! gc.CambioAplicado);
            }
            private set
            {
                GestionDeCambioPendiente = value;
            } 
        }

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

        private string _materia;
        public string Materia
        {
            get
            {
                return _materia;
            }
            set
            {
                if (value != _materia)
                {
                    _materia = value;
                    this.SetModified();
                }
            }
        }

        private string _modulo;
        public string Modulo
        {
            get
            {
                return _modulo;
            }
            set
            {
                if (value != _modulo)
                {
                    _modulo = value;
                    this.SetModified();
                }
            }
        }

        private string _edicion;
        public string Edicion
        {
            get
            {
                return _edicion;
            }
            set
            {
                if (value != _edicion)
                {
                    _edicion = value;
                    this.SetModified();
                }
            }
        }

        private int _idedicion;
        public int IdEdicion
        {
            get
            {
                return _idedicion;
            }
            set
            {
                if (value != _idedicion)
                {
                    _idedicion = value;
                    this.SetModified();
                }
            }
        }

        private string _programa;
        public string Programa
        {
            get
            {
                return _programa;
            }
            set
            {
                if (value != _programa)
                {
                    _programa = value;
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
        public Estado estado { get; set; }

        public MaterialExtracurricular MaterialExtracurricular { get; set; }

        private string _lineaPrograma;
        public string LineaPrograma  {
                    get
                    {
                        return _lineaPrograma;
                    }
                    set
                    {
                        if (value != _lineaPrograma)
                        {
                            _lineaPrograma = value;
                            this.SetModified();
                        }
                    }
                }

        private string _tipoPrograma;
        public string TipoPrograma  {
            get
            {
                return _tipoPrograma;
            }
            set
            {
                if (value != _tipoPrograma)
                {
                    _tipoPrograma = value;
                    this.SetModified();
                }
            }
        }

        private int _idPrograma;
        public int IdPrograma  {
            get
            {
                return _idPrograma;
            }
            set
            {
                if (value != _idPrograma)
                {
                    _idPrograma = value;
                    this.SetModified();
                }
            }
        }

        private int _idModulo;
        public int IdModulo  {
            get
            {
                return _idModulo;
            }
            set
            {
                if (value != _idModulo)
                {
                    _idModulo = value;
                    this.SetModified();
                }
            }
        }

        private int _idMateria;
        public int IdMateria  {
                    get
                    {
                        return _idMateria;
                    }
                    set
                    {
                        if (value != _idMateria)
                        {
                            _idMateria = value;
                            this.SetModified();
                        }
                    }
                }

        private int _IdlineaPrograma;
        public int IdLineaPrograma
        {
            get
            {
                return _IdlineaPrograma;
            }
            set
            {
                if (value != _IdlineaPrograma)
                {
                    _IdlineaPrograma = value;
                    this.SetModified();
                }
            }
        }

        private int _IdTipoPrograma;
        public int IdTipoPrograma
        {
            get
            {
                return _IdTipoPrograma;
            }
            set
            {
                if (value != _IdTipoPrograma)
                {
                    _IdTipoPrograma = value;
                    this.SetModified();
                }
            }
        }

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

        private string _linkOneDrive;
        public string LinkOneDrive
        {
            get
            {
                return _linkOneDrive;
            }
            set
            {
                if (value != _linkOneDrive)
                {
                    _linkOneDrive = value;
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

        private string _usuarioSecretaria;
        public string UsuarioSecretaria
        {
            get
            {
                return _usuarioSecretaria;
            }
            set
            {
                if (value != _usuarioSecretaria)
                {
                    _usuarioSecretaria = value;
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

        private bool _unicomodulo;
        public bool UnicoModulo
        {
            get
            {
                return _unicomodulo;
            }
            set
            {
                if (value != _unicomodulo)
                {
                    _unicomodulo = value;
                    this.SetModified();
                }
            }
        }

        private string _urlAulaVirtual;
        public string UrlAulaVirtual
        {
            get
            {
                return _urlAulaVirtual;
            }
            set
            {
                if (value != _urlAulaVirtual)
                {
                    _urlAulaVirtual = value;
                    this.SetModified();
                }
            }
        }

        private string _passwordAulaVirtual;
        public string PasswordAulaVirtual
        {
            get
            {
                return _passwordAulaVirtual;
            }
            set
            {
                if (value != _passwordAulaVirtual)
                {
                    _passwordAulaVirtual = value;
                    this.SetModified();
                }
            }
        }

        public string GetDescripcionCampusVirtual
        {
            get
            {
                return _campusvirtual? "Campus Virtual":"Material Académico";
            }
            
        }

        public int EstadoAnterior { get; set; }
        public string FEM { get; set; }
        public DateTime FechaEnviado { get; set; }
        public Envio() 
        {
            // si id == -1 entonces el registro es nuevo
            IdEnvio = -1;
            this.Modified = false;
            estado = new Estado();
            IdEstado = estado.IdEstado;
            Bloques = new List<Bloque>();
            Destinatarios = new List<Destinatario>(); 
            MaterialExtracurricular = new MaterialExtracurricular();
            FechaEstado = DateTime.Now;
            FechaCreacion = DateTime.Now;
            GestionesDeCambio = new List<GestionDeCambio>();
            VersionCarpeta = 0;
        }


        public IEnumerable<BloquePorFecha> GetBloquesPorFecha()
        {

            IEnumerable<BloquePorFecha> groupedList = this.Bloques.OrderBy(b=>b.Turno).Where(bn=>!bn.EnEliminacion).GroupBy(b => b.Fecha).Select(bg => new BloquePorFecha { Header = bg.Key, Bloques = bg.ToList() }).OrderBy(b=>b.Header);

            return groupedList;
        }


        public IEnumerable<BloquePorFecha> GetBloquesPorFechaEnClase()
        {
            IEnumerable<BloquePorFecha> groupedList = this.Bloques.GroupBy(b => b.Fecha).Select(bg => new BloquePorFecha { Header = bg.Key, Bloques = bg.ToList() }).OrderBy(b => b.Header);

            return groupedList;
        }

    }

}
