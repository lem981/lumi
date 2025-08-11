using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.Envios
{
    public class GestionDeCambio
    {
        public int IdEnvio { get; private set; }
        public int IdGestionDeCambio { get; private set; }
        public int IdSiplac{ get; private set; }
        public DateTime Fecha { get; private set; }
        public int IdBloqueSiplac { get; private set; }
        public int IdActividadSiplac { get; private set; }
        public bool Procesada { get; private set; }
        public TipoGestionCambio TipoGC { get; private set; }
        public bool CambioAplicado 
        {
            get 
            { 
                return IdGestionDeCambio != -1; 
            }
            private set
            {
                CambioAplicado = value;
            } 
        }

        public GestionDeCambio()
        {
            this.IdGestionDeCambio = -1;
        }

        public GestionDeCambio(int idSiplc, bool procesada, TipoGestionCambio tipoGc, int idBloqueSiplac): this()
        {
            this.IdSiplac = idSiplc;
            this.Procesada = procesada;
            this.TipoGC = tipoGc;
            this.Fecha = DateTime.Now;
            this.IdBloqueSiplac = idBloqueSiplac;
        }

        public GestionDeCambio(int idSiplc, bool procesada, TipoGestionCambio tipoGc, int idBloqueSiplac, int idActividadSiplac)
            : this(idSiplc, procesada,  tipoGc, idBloqueSiplac)
        {
            this.IdActividadSiplac = idActividadSiplac;
        }

        public enum TipoGestionCambio
        {
            Material,
            Profesor,
            Bloque,
        };

    }
}
