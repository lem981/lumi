
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio TipoCambio
  /// </summary>
	[Serializable]
	public class TipoCambio : BusinessEntityComponent
	{
		int _id;
		DateTime _fecha;
		decimal _paridad;
		

		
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
		/// Retorna o Asigna el atributo Fecha.
		/// </summary>
		/// <value>El atributo Fecha.</value>
		public DateTime Fecha
		{
			get{ return _fecha;}
			set{ _fecha = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo Paridad.
		/// </summary>
		/// <value>El atributo Paridad.</value>
		public decimal Paridad
		{
			get{ return _paridad;}
			set{ _paridad = value;}
		}
	}
}