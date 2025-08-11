
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio PedidoIAEPDetalle
  /// </summary>
	[Serializable]
	public class PedidoIAEPDetalle : BusinessEntityComponent
	{
		int _id;
		int _idPedidoIAEPublishing;
		int _idMaterialAcademico;
		int _cantidadImpresiones;
		DateTime _fechaVencimiento;
		decimal _precioUnitarioUSD;
		decimal _precioUnitarioPesos;
		string _relacionDRMAnalizar;
		

		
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
		/// Retorna o Asigna el atributo IdPedidoIAEPublishing.
		/// </summary>
		/// <value>El atributo IdPedidoIAEPublishing.</value>
		public int IdPedidoIAEPublishing
		{
			get{ return _idPedidoIAEPublishing;}
			set{ _idPedidoIAEPublishing = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo IdMaterialAcademico.
		/// </summary>
		/// <value>El atributo IdMaterialAcademico.</value>
		public int IdMaterialAcademico
		{
			get{ return _idMaterialAcademico;}
			set{ _idMaterialAcademico = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo CantidadImpresiones.
		/// </summary>
		/// <value>El atributo CantidadImpresiones.</value>
		public int CantidadImpresiones
		{
			get{ return _cantidadImpresiones;}
			set{ _cantidadImpresiones = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo FechaVencimiento.
		/// </summary>
		/// <value>El atributo FechaVencimiento.</value>
		public DateTime FechaVencimiento
		{
			get{ return _fechaVencimiento;}
			set{ _fechaVencimiento = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo PrecioUnitarioUSD.
		/// </summary>
		/// <value>El atributo PrecioUnitarioUSD.</value>
		public decimal PrecioUnitarioUSD
		{
			get{ return _precioUnitarioUSD;}
			set{ _precioUnitarioUSD = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo PrecioUnitarioPesos.
		/// </summary>
		/// <value>El atributo PrecioUnitarioPesos.</value>
		public decimal PrecioUnitarioPesos
		{
			get{ return _precioUnitarioPesos;}
			set{ _precioUnitarioPesos = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo RelacionDRMAnalizar.
		/// </summary>
		/// <value>El atributo RelacionDRMAnalizar.</value>
		public string RelacionDRMAnalizar
		{
			get{ return _relacionDRMAnalizar;}
			set{ _relacionDRMAnalizar = value;}
		}
		
	}
}