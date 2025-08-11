
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio Industria
  /// </summary>
	[Serializable]
	public class Industria : BusinessEntityComponent
	{
		int _id;
		string _codigo;
		string _descripcion;
		int _idSectorEspecifico;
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
		/// Retorna o Asigna el atributo Codigo.
		/// </summary>
		/// <value>El atributo Codigo.</value>
		public string Codigo
		{
			get{ return _codigo;}
			set{ _codigo = value;}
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
		/// Retorna o Asigna el atributo IdSectorEspecifico.
		/// </summary>
		/// <value>El atributo IdSectorEspecifico.</value>
		public int IdSectorEspecifico
		{
			get{ return _idSectorEspecifico;}
			set{ _idSectorEspecifico = value;}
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