
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio Rol
  /// </summary>
	[Serializable]
	public class Rol : BusinessEntityComponent
	{
		int _iD;
		string _nombre;
		byte[] _tS;
		

		
		/// <summary>
		/// Retorna o Asigna el atributo Id.
		/// </summary>
		/// <value>El atributo Id.</value>
		public int Id
		{
			get{ return _iD;}
			set{ _iD = value;}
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
		
		/// <summary>
		/// Retorna o Asigna el atributo TS.
		/// </summary>
		/// <value>El atributo TS.</value>
		public byte[] TS
		{
			get{ return _tS;}
			set{ _tS = value;}
		}
		
	}
}