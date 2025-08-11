
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio SectorEspecifico
  /// </summary>
	[Serializable]
	public class SectorEspecifico : BusinessEntityComponent
	{
		int _id;
		string _descripcionSector;
		string _descripcionDetallada;
		string _codigo;
		byte[] _ts;
		

		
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
		/// Retorna o Asigna el atributo DescripcionSector.
		/// </summary>
		/// <value>El atributo DescripcionSector.</value>
		public string DescripcionSector
		{
			get{ return _descripcionSector;}
			set{ _descripcionSector = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo DescripcionDetallada.
		/// </summary>
		/// <value>El atributo DescripcionDetallada.</value>
		public string DescripcionDetallada
		{
			get{ return _descripcionDetallada;}
			set{ _descripcionDetallada = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo Codigo.
		/// </summary>
		/// <value>El atributo Codigo.</value>
		public string Codigo
		{
			get{ return _codigo;}
			set{ _codigo = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo Ts.
		/// </summary>
		/// <value>El atributo Ts.</value>
		public byte[] Ts
		{
			get{ return _ts;}
			set{ _ts = value;}
		}
		
	}
}