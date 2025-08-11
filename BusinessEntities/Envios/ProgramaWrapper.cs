using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.Envios
{
    public class ProgramaWrapper
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public bool Electivo { get; set; }
        public string DataValue { get; set; }
        public bool CampusVirtual { get; set; }
        public string UrlAulaVirtual { get; set; }
        public string PasswordAulaVirtual { get; set; }
    }
}
