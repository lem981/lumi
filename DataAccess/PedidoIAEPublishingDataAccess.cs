using System;
using System.Data;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad PedidoIAEPublishing
	/// </summary>
	public class PedidoIAEPublishingDataAccess : DataAccessComponent
	{
		private EntityAdapter<PedidoIAEPublishing> _adapter = new EntityAdapter<PedidoIAEPublishing>();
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
			mappings.Add("IdUsuarioIAEP","Id_UsuarioIAEP");
			mappings.Add("Fecha","Fecha");
			mappings.Add("IdEstadoPedido","Id_EstadoPedido");
			mappings.Add("IdTipoPago","Id_TipoPago");
			mappings.Add("MontoTotalUSD","MontoTotalUSD");
			mappings.Add("MontoTotalPesos","MontoTotalPesos");
			mappings.Add("CodigoTranzaccion","CodigoTranzaccion");
			mappings.Add("MensajeErrorPago","MensajeErrorPago");
			mappings.Add("Facturado","Facturado");
			mappings.Add("NroFactura","NroFactura");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="PedidoIAEPublishing"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="PedidoIAEPublishing" /></param>
		/// <returns>Un objeto <see cref="PedidoIAEPublishing"/>.</returns>
		public PedidoIAEPublishing Get (int id)
		{
			PedidoIAEPublishing pedidoIAEPublishing;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("PedidoIAEPublishing_Get_sp", id))
			{
				 pedidoIAEPublishing = this._adapter.ExecuteOne(reader, _mappings);
			}
			return pedidoIAEPublishing;
		}

        /// <summary>
        /// Retorna un objeto <see cref="PedidoIAEPublishing"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="PedidoIAEPublishing" /></param>
        /// <returns>Un objeto <see cref="PedidoIAEPublishing"/>.</returns>
        public PedidoIAEPublishing Get(int id, int idUsuarioPublishing)
        {
            PedidoIAEPublishing pedidoIAEPublishing;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("PedidoIAEPublishing_Get_sp", id))
            {
                pedidoIAEPublishing = this._adapter.ExecuteOne(reader, _mappings);
            }
            if( pedidoIAEPublishing.IdUsuarioIAEP.Equals(idUsuarioPublishing))
                return pedidoIAEPublishing;

            return new PedidoIAEPublishing();
        }

        /// <summary>
        /// Retorno los pedidos relacionados a un usuarioIAE
        /// </summary>
        /// <param name="idUsuarioIAEP"></param>
        /// <returns></returns>
        public List<PedidoIAEPublishing> GetByUsuarioIAEPublishing(int idUsuarioIAEP)
        {
            List<PedidoIAEPublishing> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("PedidoIAEPublishing_GetByUsuarioIAEP_Sel",idUsuarioIAEP))
            {
                objects = (List<PedidoIAEPublishing>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

        /// <summary>
        /// Retornoa el nuevo pedido para SharePoint
        /// </summary>
        /// <param name="idUsuarioIAEP"></param>
        /// <param name="idEstadoPedido"></param>
        /// <returns></returns>
        public PedidoIAEPublishing GetNewPedidoSharePoint(int idUsuarioIAEP, int idEstadoPedido)
        {
            PedidoIAEPublishing pedidoIAEPublishing;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("GetPedidoSharePointNew_Get_sp", idUsuarioIAEP,idEstadoPedido))
            {
                pedidoIAEPublishing = this._adapter.ExecuteOne(reader, _mappings);
            }
            return pedidoIAEPublishing;
        }

        /// <summary>
        /// Retona el datasouce de admin pedido
        /// </summary>
        /// <param name="fechaDesde"></param>
        /// <param name="fechaHasta"></param>
        /// <param name="idEstado"></param>
        /// <param name="isFacturado"></param>
        /// <param name="idUsuarioIaeP"></param>
        /// <param name="idTipoUsuario"></param>
        /// <returns></returns>
        public DataSet GetPedidoDataSource(DateTime fechaDesde, DateTime fechaHasta, int idEstado, bool isFacturado, int idUsuarioIaeP, int idTipoUsuario)
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("PedidoIAEP_grd_Sp", fechaDesde, fechaHasta, idEstado, isFacturado, idUsuarioIaeP, idTipoUsuario);
        }
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as PedidoIAEPublishing.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<PedidoIAEPublishing> List()
		{
			ICollection<PedidoIAEPublishing> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("PedidoIAEPublishing_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as PedidoIAEPublishing.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<PedidoIAEPublishing> GetList()
		{
			List<PedidoIAEPublishing> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("PedidoIAEPublishing_Sel_sp"))
			{
				objects = (List<PedidoIAEPublishing>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as PedidoIAEPublishing.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<PedidoIAEPublishing> GetList(string value, string text)
		{
			List<PedidoIAEPublishing> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("PedidoIAEPublishing_Sel_sp"))
			{
				objects = (List<PedidoIAEPublishing>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(PedidoIAEPublishing), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as PedidoIAEPublishing.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("PedidoIAEPublishing_Sel_sp");
			return(ds);
		}        
		
		/// <summary>
		/// Inserta un objeto <see cref="PedidoIAEPublishing"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="pedidoIAEPublishing">El objeto <see cref="PedidoIAEPublishing"/> a insertar.</param>
		public void Insert(PedidoIAEPublishing pedidoIAEPublishing)
		{
			if(pedidoIAEPublishing == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
            string _result = db.ExecuteDataSet("PedidoIAEPublishing_Ins_sp", pedidoIAEPublishing.IdUsuarioIAEP, pedidoIAEPublishing.Fecha, pedidoIAEPublishing.IdEstadoPedido, pedidoIAEPublishing.IdTipoPago, pedidoIAEPublishing.MontoTotalUSD, pedidoIAEPublishing.MontoTotalPesos, pedidoIAEPublishing.CodigoTranzaccion, pedidoIAEPublishing.MensajeErrorPago, pedidoIAEPublishing.Facturado, pedidoIAEPublishing.NroFactura).Tables[0].Rows[0][0].ToString();
            pedidoIAEPublishing.Id = int.Parse(_result);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="PedidoIAEPublishing"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="pedidoIAEPublishing">El objeto <see cref="PedidoIAEPublishing"/> a actualizar.</param>
		public int Update(PedidoIAEPublishing pedidoIAEPublishing)
		{
			if(pedidoIAEPublishing == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("PedidoIAEPublishing_Upd_sp", pedidoIAEPublishing.Id,pedidoIAEPublishing.IdUsuarioIAEP,pedidoIAEPublishing.Fecha,pedidoIAEPublishing.IdEstadoPedido,pedidoIAEPublishing.IdTipoPago,pedidoIAEPublishing.MontoTotalUSD,pedidoIAEPublishing.MontoTotalPesos,pedidoIAEPublishing.CodigoTranzaccion,pedidoIAEPublishing.MensajeErrorPago,pedidoIAEPublishing.Facturado,pedidoIAEPublishing.NroFactura));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="PedidoIAEPublishing"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="PedidoIAEPublishing" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("PedidoIAEPublishing_Del_sp", id));
		}

        /// <summary>
        /// Cancela el pedido
        /// </summary>
        /// <param name="idPedidoIAEP"></param>
        public void CancelarPedido(int idPedidoIAEP)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("PedidoIAE_Cancelar_sp", idPedidoIAEP);
        }

        /// <summary>
        /// Cambia el estado del pedido y genera el historico
        /// </summary>
        /// <param name="idPedidoIAEP"></param>
        /// <param name="idEstadoPedido"></param>
        public void CambioEstado(int idPedidoIAEP, int idEstadoPedido)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("Pedido_CambiarEstado_Sp", idPedidoIAEP, idEstadoPedido);
        }
	}
}