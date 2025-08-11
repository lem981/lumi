using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.Envios
{
    [Serializable()]
    public class BloqueFrontEnd
    {
        public int IdEnvio { get; set; }
        public int IdBloque { get; set; }
        public int VersionCarpeta { get; set; }
        public string Titulo { get; set; }
        public string Materia { get; set; }
        public DateTime Fecha { get; set; }
        public int Turno { get; set; }
        public string Aula { get; set; }
        public string Horario { get; set; }
        public List<ProfesorFrontEnd> Profesores;
        public List<ActividadFrontEnd> Actividades;
        public List<ModificacionBloque> ModificacionesBloque{get;set;}
        public bool GestionDeCambioPendiente { get; set; }
        public bool GestionDeCambioBloquePendiente { get; set; }
        public int CantidadMateriales { get; set; }
        public string MaterialesEliminados { get; set; }
        public int PesoTotal { get; set; }
        public string Link { get; set; }
        public string LinkFecha { get; set; }
        public string Equipo { get; set; }

        public BloqueFrontEnd()
        {
            Profesores = new List<ProfesorFrontEnd>();
            Actividades = new List<ActividadFrontEnd>();
        }
    }
}
