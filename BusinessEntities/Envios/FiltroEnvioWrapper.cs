using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.Envios
{
    public class FiltroEnvioWrapper
    {
        public int LineaProgramaId { get; set; }
        public int TipoProgramaId { get; set; }
        public int ProgramaId { get; set; }
        public int ModuloId { get; set; }
        public int EdicionId { get; set; }
        public int MateriaId { get; set; }
        public int EstadoId { get; set; }
        public int EnvioId { get; set; }
        public string FechaCreacion { get; set; }
        public string LineaPrograma { get; set; }
        public string TipoPrograma { get; set; }
        public string Programa { get; set; }
        public string Modulo { get; set; }
        public string Edicion { get; set; }
        public string Materia { get; set; }
        public bool CampusVirtual { get; set; }
        public string UrlAulaVirtual { get; set; }
        public string PasswordAulaVirtual { get; set; }

    }
}
