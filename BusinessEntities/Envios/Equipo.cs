using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace Lumini.BusinessEntities.Envios
{
    [Serializable()]
    public class Equipo : EnvioEntity
    {
        
        private string _equipo;
        public string NombreEquipo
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


        public Equipo()
        {
            NombreEquipo = String.Empty;
        }

    }
    
    
}
