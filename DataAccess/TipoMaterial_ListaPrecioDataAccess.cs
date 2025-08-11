using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;


namespace Lumini.DataAccess
{
    public class TipoMaterial_ListaPrecioDataAccess : DataAccessComponent
    {
        private EntityAdapter<TipoMaterial_ListaPrecio> _adapter = new EntityAdapter<TipoMaterial_ListaPrecio>();
		private static PropertyMappingCollection _mappings = InitMappings();
		
		/// <summary>
		/// Inicializa los mappings entre los campos de la base de datos
		/// y las propiedades del objeto.
		/// </summary>
		/// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("IdTipoMaterial", "idTipoMaterial");
            mappings.Add("IdTipoUsuario", "idTipoUsuario");
            mappings.Add("TipoUsuarioNombre", "Descripcion");
            mappings.Add("PrecioUSD", "PrecioUSD");
            return mappings;
        }

        /// <summary>
        /// Retorno todos los tipoMaterialListaPreecios Para el material seleccionado
        /// </summary>
        public List<TipoMaterial_ListaPrecio> List(int idTipoMaterial)
        {
            List<TipoMaterial_ListaPrecio> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("TipoMaterial_listaPrecio_Sel_SP", idTipoMaterial))
            {
                objects = (List<TipoMaterial_ListaPrecio>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

        public void Save(int idTipoMaterial, int idTipoUsuario, decimal PrecioUsd)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("TipoMatetial_ListaPrecios_Save_SP", idTipoMaterial, idTipoUsuario, PrecioUsd);
        }
    }
}
