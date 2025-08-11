
using System;
using System.Data;
using System.Collections.Generic;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio PedidoIAEPublishing
  /// </summary>
	[Serializable]
	public class PedidoIAEPublishing : BusinessEntityComponent
	{
		int _id;
		int _idUsuarioIAEP;
		DateTime _fecha;
		int _idEstadoPedido;
		int _idTipoPago;
		decimal _montoTotalUSD;
		decimal _montoTotalPesos;
		string _codigoTranzaccion;
		string _mensajeErrorPago;
		bool _facturado;
		string _nroFactura;
        List<PedidoIAEPDetalle> _pedidoDetalle = new List<PedidoIAEPDetalle>();        
		

		
		/// <summary>
		/// Retorna o Asigna el atributo Id.
		/// </summary>
		/// <value>El atributo Id.</value>
		public int Id
		{
			get{ return _id;}
			set{ _id = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo IdUsuarioIAEP.
		/// </summary>
		/// <value>El atributo IdUsuarioIAEP.</value>
		public int IdUsuarioIAEP
		{
			get{ return _idUsuarioIAEP;}
			set{ _idUsuarioIAEP = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo Fecha.
		/// </summary>
		/// <value>El atributo Fecha.</value>
		public DateTime Fecha
		{
			get{ return _fecha;}
			set{ _fecha = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo IdEstadoPedido.
		/// </summary>
		/// <value>El atributo IdEstadoPedido.</value>
		public int IdEstadoPedido
		{
			get{ return _idEstadoPedido;}
			set{ _idEstadoPedido = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo IdTipoPago.
		/// </summary>
		/// <value>El atributo IdTipoPago.</value>
		public int IdTipoPago
		{
			get{ return _idTipoPago;}
			set{ _idTipoPago = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo MontoTotalUSD.
		/// </summary>
		/// <value>El atributo MontoTotalUSD.</value>
		public decimal MontoTotalUSD
		{
			get{ return _montoTotalUSD;}
			set{ _montoTotalUSD = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo MontoTotalPesos.
		/// </summary>
		/// <value>El atributo MontoTotalPesos.</value>
		public decimal MontoTotalPesos
		{
			get{ return _montoTotalPesos;}
			set{ _montoTotalPesos = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo CodigoTranzaccion.
		/// </summary>
		/// <value>El atributo CodigoTranzaccion.</value>
		public string CodigoTranzaccion
		{
			get{ return _codigoTranzaccion;}
			set{ _codigoTranzaccion = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo MensajeErrorPago.
		/// </summary>
		/// <value>El atributo MensajeErrorPago.</value>
		public string MensajeErrorPago
		{
			get{ return _mensajeErrorPago;}
			set{ _mensajeErrorPago = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo Facturado.
		/// </summary>
		/// <value>El atributo Facturado.</value>
		public bool Facturado
		{
			get{ return _facturado;}
			set{ _facturado = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo NroFactura.
		/// </summary>
		/// <value>El atributo NroFactura.</value>
		public string NroFactura
		{
			get{ return _nroFactura;}
			set{ _nroFactura = value;}
		}

        /// <summary>
        /// Retorna o asigna el atributo PedidoDetalle
        /// </summary>
        public List<PedidoIAEPDetalle> PedidoDetalle
        {
            get { return _pedidoDetalle; }
            set { _pedidoDetalle = value; }
        }
		
	}
}