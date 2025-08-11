using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FrontEnd.Entities
{
    public class BloquePorTurno
    {
        public List<BloqueFrontEnd> Bloques { get; set; }
        public string Horario { get; set; }

        public BloquePorTurno() {
            Bloques = new List<BloqueFrontEnd>();
        }
    }
}
