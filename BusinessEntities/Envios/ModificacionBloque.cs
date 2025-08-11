using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.Envios
{
    [Serializable()]
    public class ModificacionBloque:EnvioEntity
    {
        public enum TipoCambioEnum
        {
            Horario,
            Aula
        };
        public int IdCambio { get; private set; }
        public int IdBloque { get; private set; }
        public int IdEnvio { get; private set; }

        public TipoCambioEnum TipoCambio { get; set; }

        private int _idSiplac;
        public int IdSiplac
        {
            get
            {
                return _idSiplac;
            }
            set
            {
                if (value != _idSiplac)
                {
                    _idSiplac = value;
                    this.SetModified();
                }
            }
        }

        public DateTime Fecha { get; set; }
        public ModificacionBloque() {
            // si id == -1 entonces el registro es nuevo
            IdCambio = -1;
        }
    }
}
