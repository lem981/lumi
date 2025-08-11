using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.Envios
{
    public class Usuario
    {
        public int UsuarioID { get;private set; }
        public string ADNickName { get; set; }
        public string Password { get; set; }
        public bool LogAD { get; set; }
        public bool ExisteAD { get; set; }
        public bool ExisteCRM { get; set; }
        public bool EsValido { get; set; }
        public bool CredencialesEnviadas { get; set; }
    }
}
