using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using FrontEndDRM.Entities;


namespace FrontEndDRM.Models
{
    public class EnvioDRMViewModel 
    {
        private string _culture = System.Threading.Thread.CurrentThread.CurrentUICulture.Name;

        public int IdEnvio { get; set; }
        public List<MaterialDRMFrontEnd> MaterialAdjuntos { get; set; }
        public List<MaterialDRMFrontEnd> Materiales { get; set; }
        public List<DestinatarioDRMFrontEnd> Destinatarios { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public int IdEstado { get; set; }
        public DateTime FechaEstado { get; set; }
        public string MotivoUltimoRechazo { get; set; }
        public string UsuarioCreacion { get; set; }
        public string UsuarioModificacion { get; set; }
        public string UsuarioSecretaria { get; set; }
        public string LinkFrontEnd { get; set; }
        public int VersionCarpeta { get; set; }
        public bool CampusVirtual { get; set; }
        public DateTime FechaEnviado { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaCaducidad { get; set; }
        public int Copias { get; set; }
        public bool isCaducado { get; set; }
        public long PesoZip { get; set; }
        public bool isPublishing { get; set; }

    }
}
