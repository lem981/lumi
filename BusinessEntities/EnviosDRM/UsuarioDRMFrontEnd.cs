using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.EnviosDRM
{
    public class UsuarioDRMFrontEnd 
    {
        public int UsuarioID { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public bool EsValido { get; set; }
        public bool CredencialesEnviadas { get; set; }
        public string UserName { get; set; }
        public string Apellido  { get; set; }
        public string Nombre { get; set; }
        public string SegundoNombre { get; set; }
       
    }
}
