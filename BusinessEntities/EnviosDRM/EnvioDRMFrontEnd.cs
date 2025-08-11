using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;

namespace Lumini.BusinessEntities.EnviosDRM
{
    public class EnvioDRMFrontEnd 
    {
        public int IdEnvio { get; set; }
        public List<MaterialDRMFrontEnd> MaterialAdjuntos { get;  set; }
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
        public long PesoZip { get; set; }
        public bool isPublishing { get; set; }

        public EnvioDRMFrontEnd()
        {
            IdEnvio             = -1;
            MaterialAdjuntos    = new List<MaterialDRMFrontEnd>();
            Materiales          = new List<MaterialDRMFrontEnd>();
            Destinatarios       = new List<DestinatarioDRMFrontEnd>();
            FechaEstado         = DateTime.Now;
            FechaCreacion       = DateTime.Now;
            FechaCaducidad      = DateTime.Now;
            Descripcion         = String.Empty;
            Copias = 0;
            FechaCaducidad      = DateTime.Now;
            VersionCarpeta      = 0;
        }
        
    }

}
