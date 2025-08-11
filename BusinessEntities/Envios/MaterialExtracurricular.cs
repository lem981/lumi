using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace Lumini.BusinessEntities.Envios
{
    public class MaterialExtracurricular : EnvioEntity
    {
        public int IdEnvio { get; private set; }

        private string _referenciaAlDocumento;
        public string ReferenciaAlDocumento
        {
            get
            {
                return _referenciaAlDocumento;
            }
            set
            {
                if (value != _referenciaAlDocumento)
                {
                    _referenciaAlDocumento = value;
                    this.SetModified();
                }
            }
        }

        private string _nombre;
        public string Nombre
        {
            get
            {
                return _nombre;
            }
            set
            {
                if (value != _nombre)
                {
                    _nombre = value;
                    this.SetModified();
                }
            }
        }

        public bool esEnvioNuevo{ get; set; }

        public MaterialExtracurricular()
        {

        }
    }
}