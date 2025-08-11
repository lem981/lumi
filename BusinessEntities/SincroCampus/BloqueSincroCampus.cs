using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Lumini.BusinessEntities.Envios;

namespace Lumini.BusinessEntities.SincroCampus
{
    [Serializable]
    public class BloqueSincroCampus
    {
        public int IdEnvio { get; set; }
        public int IdBloque { get; set; }
        public int IdSiplac { get; set; }
        public string Materia { get; set; }
        public string Area { get; set; }
        public string Titulo { get; set; }
        public DateTime Fecha { get; set; }
        public string Horario { get; set; }
        public int Turno { get; set; }
        public string Aula { get; set; }
        public int VersionCarpeta { get; set; }
        public ICollection<ActividadSincroCampus> Actividades { get; set; }
        public List<ModificacionBloque> ModificacionesBloque {get; set; }
        public bool GestionDeCambioPendiente { get; set; }
        public bool GestionDeCambioBloquePendiente { get; set; }
        public int CantidadMateriales { get; set; }
        public string MaterialesEliminados { get; set; }
        public int PesoTotal { get; set; }
        public string Equipo { get; set; }
        public BloqueSincroCampus()
        {
            Actividades = new Collection<ActividadSincroCampus>();
            ModificacionesBloque = new List<ModificacionBloque>();
        }
    }

    [Serializable]
    public class BloqueListaSincroCampus
    {
        public IList<BloqueSincroCampus> Bloques { get; set; }
        public DateTime FechaInicial { get; set; }
        public DateTime FechaFinal { get; set; }
        public string Link { get; set; }
        public string MaterialExtracurricular { get; set; }
        public string LinkMaterialExtracurricular { get; set; }

        public BloqueListaSincroCampus()
        {
            Bloques = new List<BloqueSincroCampus>();
        }
    }
}
