using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.Envios
{
    public class Estado : EnvioEntity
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

        public Estado()
        {
            // el ID se inicializa con el estado 'En revision'
            IdEstado = 1;
        }
    }
}
