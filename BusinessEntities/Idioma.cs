
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio Idioma
  /// </summary>
	[Serializable]
	public class Idioma : BusinessEntityComponent
	{
		int _id;
		string _descripcionCorta;
		string _descripcion;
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
		/// Retorna o Asigna el atributo DescripcionCorta.
		/// </summary>
		/// <value>El atributo DescripcionCorta.</value>
		public string DescripcionCorta
		{
			get{ return _descripcionCorta;}
			set{ _descripcionCorta = value;}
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