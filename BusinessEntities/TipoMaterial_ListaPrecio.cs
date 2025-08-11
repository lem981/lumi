using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities
{
    public class TipoMaterial_ListaPrecio
    {
        int _idTipoMaterial;
        int _idTipoUsuario;
        string _descripcion;
        decimal _precioUSD;

        /// <summary>
        /// Retorna o asigna el atributo idTipoMaterial
        /// </summary>
        public int IdTipoMaterial
        {
            get { return _idTipoMaterial; }
            set { _idTipoMaterial = value; }
        }

        /// <summary>
        /// Retorna o asigna el atriburo idTipoUsuario
        /// </summary>
        public int IdTipoUsuario
        {
            get { return _idTipoUsuario; }
            set { _idTipoUsuario = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo TipoUsuarioNombre
        /// </summary>
        public string TipoUsuarioNombre
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }
        
        /// <summary>
        /// /Retorna o asigna el atributo PrecioUSD
        /// </summary>
        public decimal PrecioUSD
        {
            get { return _precioUSD; }
            set { _precioUSD = value; }
        }                            
    }
}
