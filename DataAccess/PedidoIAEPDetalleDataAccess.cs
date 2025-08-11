using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad PedidoIAEPDetalle
	/// </summary>
	public class PedidoIAEPDetalleDataAccess : DataAccessComponent
	{
		private EntityAdapter<PedidoIAEPDetalle> _adapter = new EntityAdapter<PedidoIAEPDetalle>();
		private static PropertyMappingCollection _mappings = InitMappings();
		
		/// <summary>
		/// Inicializa los mappings entre los campos de la base de datos
		/// y las propiedades del objeto.
		/// </summary>
		/// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
		private static PropertyMappingCollection InitMappings()
		{
			PropertyMappingCollection mappings = new PropertyMappingCollection();
			mappings.Add("Id","Id");
			mappings.Add("IdPedidoIAEPublishing","Id_PedidoIAEPublishing");
			mappings.Add("IdMaterialAcademico","Id_MaterialAcademico");
			mappings.Add("CantidadImpresiones","CantidadImpresiones");
			mappings.Add("FechaVencimiento","FechaVencimiento");
			mappings.Add("PrecioUnitarioUSD","PrecioUnitarioUSD");
			mappings.Add("PrecioUnitarioPesos","PrecioUnitarioPesos");
			mappings.Add("RelacionDRMAnalizar","RelacionDRM_Analizar");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="PedidoIAEPDetalle"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="PedidoIAEPDetalle" /></param>
		/// <returns>Un objeto <see cref="PedidoIAEPDetalle"/>.</returns>
		public PedidoIAEPDetalle Get (int id)
		{
			PedidoIAEPDetalle pedidoIAEPDetalle;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("PedidoIAEP_Detalle_Get_sp", id))
			{
				 pedidoIAEPDetalle = this._adapter.ExecuteOne(reader, _mappings);
			}
			return pedidoIAEPDetalle;
		}

        /// <summary>
        /// Retorna el detalle del pedido
        /// </summary>
        /// <param name="idPadidoIAEP"></param>
        /// <returns></returns>
        public List<PedidoIAEPDetalle> GetByPedido(int idPadidoIAEP)
        {
            List<PedidoIAEPDetalle> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("PedidoIAEP_Detalle_GetBy_Pedido_sp",idPadidoIAEP))
            {
                objects = (List<PedidoIAEPDetalle>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as PedidoIAEPDetalle.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<PedidoIAEPDetalle> List()
		{
			ICollection<PedidoIAEPDetalle> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("PedidoIAEP_Detalle_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as PedidoIAEPDetalle.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<PedidoIAEPDetalle> GetList()
		{
			List<PedidoIAEPDetalle> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("PedidoIAEP_Detalle_Sel_sp"))
			{
				objects = (List<PedidoIAEPDetalle>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as PedidoIAEPDetalle.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<PedidoIAEPDetalle> GetList(string value, string text)
		{
			List<PedidoIAEPDetalle> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("PedidoIAEP_Detalle_Sel_sp"))
			{
				objects = (List<PedidoIAEPDetalle>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(PedidoIAEPDetalle), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as PedidoIAEPDetalle.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("PedidoIAEP_Detalle_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="PedidoIAEPDetalle"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="pedidoIAEPDetalle">El objeto <see cref="PedidoIAEPDetalle"/> a insertar.</param>
		public void Insert(PedidoIAEPDetalle pedidoIAEPDetalle)
		{
			if(pedidoIAEPDetalle == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			pedidoIAEPDetalle.Id = int.Parse(db.ExecuteDataSet("PedidoIAEP_Detalle_Ins_sp", pedidoIAEPDetalle.IdPedidoIAEPublishing,pedidoIAEPDetalle.IdMaterialAcademico,pedidoIAEPDetalle.CantidadImpresiones,pedidoIAEPDetalle.FechaVencimiento,pedidoIAEPDetalle.PrecioUnitarioUSD,pedidoIAEPDetalle.PrecioUnitarioPesos,pedidoIAEPDetalle.RelacionDRMAnalizar).Tables[0].Rows[0][0].ToString());
		}
              
		
		/// <summary>
		/// Actualiza un objeto <see cref="PedidoIAEPDetalle"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="pedidoIAEPDetalle">El objeto <see cref="PedidoIAEPDetalle"/> a actualizar.</param>
		public int Update(PedidoIAEPDetalle pedidoIAEPDetalle)
		{
			if(pedidoIAEPDetalle == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("PedidoIAEP_Detalle_Upd_sp", pedidoIAEPDetalle.Id,pedidoIAEPDetalle.IdPedidoIAEPublishing,pedidoIAEPDetalle.IdMaterialAcademico,pedidoIAEPDetalle.CantidadImpresiones,pedidoIAEPDetalle.FechaVencimiento,pedidoIAEPDetalle.PrecioUnitarioUSD,pedidoIAEPDetalle.PrecioUnitarioPesos,pedidoIAEPDetalle.RelacionDRMAnalizar));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="PedidoIAEPDetalle"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="PedidoIAEPDetalle" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("PedidoIAEP_Detalle_Del_sp", id));
		}
	}
}