
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio Objeto
  /// </summary>
	[Serializable]
	public class Objeto : BusinessEntityComponent
	{
		int _id;
		string _nombre;
		

		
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
		/// Retorna o Asigna el atributo Nombre.
		/// </summary>
		/// <value>El atributo Nombre.</value>
		public string Nombre
		{
			get{ return _nombre;}
			set{ _nombre = value;}
		}
		
	}
}