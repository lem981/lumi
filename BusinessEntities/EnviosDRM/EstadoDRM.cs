using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.EnviosDRM
{
    public class EstadoDRM : EnvioEntityDRM
    {
        public int IdEstado { get; private set; }
        private string _nombre;
        public string Nombre        
        {
            get
            {
                return _nombre;
            }
            set
            {
                if (value != _nombre)
                {
                    _nombre = value;
                    this.SetModified();
                }
            }
        }

        public EstadoDRM()
        {
            // el ID se inicializa con el estado 'En revision'
            IdEstado = 1;
        }
    }
}
