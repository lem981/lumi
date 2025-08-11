using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessLogic.Enumeraciones
{
    
        public enum Procesos
        { 
            Alta,
            Baja, 
            BPM,
            BPM_CambioEstado,
            Consulta,
            GetMaterialAcademico_WCF,
            Modificacion,
            Alta_Persona,
            Modificacion_Persona,
            Envio,
            Generacion_OPN,
            Eliminacion_OPN,
            GrpConsulta_PDF,
            MaterialDigital,
            DRM,
            DRM_PDF
        }
}
