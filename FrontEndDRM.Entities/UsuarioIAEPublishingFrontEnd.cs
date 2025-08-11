using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FrontEndDRM.Entities
{
    public class UsuarioIAEPublishingFrontEnd 
    {
        public int Id { get; set; }
        public string UsuarioLogin { get; set; }
        public string UsuarioPassword { get; set; }
        public DateTime UsuarioFechaUltimaModPass { get; set; }
        public string UsuarioNombre { get; set; }
        public string UsuarioSegundoNombre { get; set; }
        public string UsuarioApellido { get; set; }
        public string UsuarioIniciales { get; set; }
        public string UsuarioEmail { get; set; }
        public string UsuarioEmailAlternativo { get; set; }
        public string UsuarioTelefono { get; set; }
        public string UsuarioCelular { get; set; }
        public bool Probado_IAEP { get; set; }
        public bool UsuarioActivo { get; set; }
        public bool UsuarioBloqueado { get; set; }
        public int UsuarioCantIntentosFallidos { get; set; }
        public bool ExcentoDoNotCopy { get; set; }
        public int IdTipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }
        public int IdTipoUsuario { get; set; }
        public bool PagoDiferido { get; set; }
        public string RestoParametrosSeguridad { get; set; }
        public string UsuarioUsuarioNT { get; set; }
        public int Genero { get; set; }
        public string Escuela { get; set; }
        public string Facultad { get; set; }
        public string Cargo { get; set; }
        public string PaginaWeb { get; set; }
        public bool IsPorfesor { get; set; }
       
    }
}
