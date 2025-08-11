
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio PedidoIAEPublishingHistoricoEstado
  /// </summary>
	[Serializable]
	public class PedidoIAEPublishingHistoricoEstado : BusinessEntityComponent
	{
		int _idPedidoIAEPublishing;
		int _idEstadoPedido;
		string _usuario;
		DateTime _fecha;
		

		
		/// <summary>
		/// Retorna o Asigna el atributo IdPedidoIAEPublishing.
		/// </summary>
		/// <value>El atributo IdPedidoIAEPublishing.</value>
		public int IdPedidoIAEPublishing
		{
			get{ return _idPedidoIAEPublishing;}
			set{ _idPedidoIAEPublishing = value;}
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
		/// Retorna o Asigna el atributo Usuario.
		/// </summary>
		/// <value>El atributo Usuario.</value>
		public string Usuario
		{
			get{ return _usuario;}
			set{ _usuario = value;}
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
		
	}
}