
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio Mencion
  /// </summary>
	[Serializable]
	public class Mencion : BusinessEntityComponent
	{
		int _id;
		string _descripcion;
		bool _firmaContrato;
		byte[] _ts;
		int _orden;
		

		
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
		/// Retorna o Asigna el atributo Descripcion.
		/// </summary>
		/// <value>El atributo Descripcion.</value>
		public string Descripcion
		{
			get{ return _descripcion;}
			set{ _descripcion = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo FirmaContrato.
		/// </summary>
		/// <value>El atributo FirmaContrato.</value>
		public bool FirmaContrato
		{
			get{ return _firmaContrato;}
			set{ _firmaContrato = value;}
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
		
		/// <summary>
		/// Retorna o Asigna el atributo Orden.
		/// </summary>
		/// <value>El atributo Orden.</value>
		public int Orden
		{
			get{ return _orden;}
			set{ _orden = value;}
		}
		
	}
}