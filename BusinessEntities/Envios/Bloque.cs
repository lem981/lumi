using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace Lumini.BusinessEntities.Envios
{
    [Serializable()]
    public class Bloque : EnvioEntity
    {
        public int IdBloque { get;private  set; }
        public int IdEnvio { get; private set; }

        private bool _terminado;
        public bool Terminado  
        {
            get
            {
                return _terminado;
            }
            set
            {
                if (value != _terminado)
                {
                    _terminado = value;
                    this.SetModified();
                }
            }
        }

        private string _titulo;
        public string Titulo
        {
            get
            {
                return _titulo;
            }
            set
            {
                if (value != _titulo)
                {
                    _titulo = value;
                    this.SetModified();
                }
            }
        }

        public string _materia;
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

        public string _area;
        public string Area
        {
            get
            {
                return _area;
            }
            set
            {
                if (value != _area)
                {
                    _area = value;
                    this.SetModified();
                }
            }
        }

        public int _turno;
        public int Turno
        {
            get
            {
                return _turno;
            }
            set
            {
                if (value != _turno)
                {
                    _turno = value;
                    this.SetModified();
                }
            }
        }

        public DateTime _fecha;
        public DateTime Fecha
        {
            get
            {
                return _fecha;
            }
            set
            {
                if (value != _fecha)
                {
                    _fecha = value;
                    this.SetModified();
                }
            }
        }

        private bool _enviado;
        public bool enviado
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

        public bool EnEliminacion { get; set; }
        public List<Actividad> Actividades{ get; set; }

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

        public string _aula;
        public string Aula
        {
            get
            {
                return _aula;
            }
            set
            {
                if (value != _aula)
                {
                    _aula = value;
                    this.SetModified();
                }
            }
        }

        public string _horario;
        public string Horario
        {
            get
            {
                return _horario;
            }
            set
            {
                if (value != _horario)
                {
                    _horario = value;
                    this.SetModified();
                }
            }
        }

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

        private string _equipo;
        public string Equipo
        {
            get
            {
                return _equipo;
            }
            set
            {
                if (value != _equipo)
                {
                    _equipo = value;
                    this.SetModified();
                }
            }
        }

        private string _tipobloque;
        public string TipoBloque
        {
            get
            {
                return _tipobloque;
            }
            set
            {
                if (value != _tipobloque)
                {
                    _tipobloque = value;
                    this.SetModified();
                }
            }
        }

        public List<ModificacionBloque> ModificacionesBloque {get;set;}

        public Bloque()
        {
            // si id == -1 entonces el registro es nuevo
            IdBloque = -1;
            Actividades = new List<Actividad>();
            ModificacionesBloque= new List<ModificacionBloque>();
            Fecha = DateTime.Now;
        }

    }
    
    [Serializable()]
    public class BloquePorFecha
    {
        public DateTime Header { get; set; }
        public List<Bloque> Bloques { get; set; }
    }

    public class BloquePorTurno
    {
        public string Turno { get; set; }
        public string TurnoEN { get; set; }
        public List<Bloque> Bloques { get; set; }

        public BloquePorTurno() 
        {
            Bloques = new List<Bloque>();
        }
    }

    
}
