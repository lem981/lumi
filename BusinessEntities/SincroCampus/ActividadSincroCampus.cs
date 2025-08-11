using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Lumini.BusinessEntities.SincroCampus
{
    [Serializable]
    public class ActividadSincroCampus
    {
        public int IdActividad { get; set; }
        public string Horario { get; set; }
        public string Titulo { get; set; }
        public bool EsNueva { get; set; }
        public ICollection<ProfesorSincroCampus> Profesores;
        public ICollection<MaterialSincroCampus> Materiales;

        public ActividadSincroCampus()
        {
            Profesores = new Collection<ProfesorSincroCampus>();
            Materiales = new Collection<MaterialSincroCampus>();
        }
    }
}
