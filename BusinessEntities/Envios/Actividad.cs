using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.Envios
{
    [Serializable()]
    public class Actividad : EnvioEntity
    {
        public int IdActividad { get; private set; }
        public int IdBloque { get; private set; }
        public int IdEnvio { get; private set; }
        public List<Material> Materiales { get; set; }
        public List<Profesor> Profesores { get; set; }
        public bool EnEliminacion { get; set; }
        public bool EsNueva { get; set; }
        public DateTime FechaAlta { get; set; }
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

        public Actividad() {
            // si id == -1 entonces el registro es nuevo
            IdActividad = -1;
            Materiales = new List<Material>();
            Profesores = new List<Profesor>();
        }

        public IEnumerable<Material> MaterialesEnCarpeta
        {
            get
            {
                return Materiales.Where(m => m.EnCarpeta);
            }
        }

        public IEnumerable<Material> MaterialesEnClase
        {
            get
            {
                return Materiales.Where(m => !m.EnCarpeta).ToList();
            }
        }



       
    }
}
