using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.Envios
{
    [Serializable()]
    public class Option
    {
        public int Id { get;  set; }
        public string Valor { get;  set; }
        public string Edicion { get; set; }
    }
}
