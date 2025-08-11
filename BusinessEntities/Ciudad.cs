
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio Ciudad
  /// </summary>
	[Serializable]
	public class Ciudad : BusinessEntityComponent
	{
		int _id;
		string _descripcion;
		int _idPais;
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
		/// Retorna o Asigna el atributo Descripcion.
		/// </summary>
		/// <value>El atributo Descripcion.</value>
		public string Descripcion
		{
			get{ return _descripcion;}
			set{ _descripcion = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo IdPais.
		/// </summary>
		/// <value>El atributo IdPais.</value>
		public int IdPais
		{
			get{ return _idPais;}
			set{ _idPais = value;}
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