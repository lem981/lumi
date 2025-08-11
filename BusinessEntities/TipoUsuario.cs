
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio TipoUsuario
  /// </summary>
	[Serializable]
	public class TipoUsuario : BusinessEntityComponent
	{
		int _id;
		string _descripcion;
		bool _tipoUsuarioDefault;
		bool _requiereAprobacion;
		bool _excentoDoNotCopy;
		bool _isPrecioDefault;
		

		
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
		/// Retorna o Asigna el atributo TipoUsuarioDefault.
		/// </summary>
		/// <value>El atributo TipoUsuarioDefault.</value>
		public bool TipoUsuarioDefault
		{
			get{ return _tipoUsuarioDefault;}
			set{ _tipoUsuarioDefault = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo RequiereAprobacion.
		/// </summary>
		/// <value>El atributo RequiereAprobacion.</value>
		public bool RequiereAprobacion
		{
			get{ return _requiereAprobacion;}
			set{ _requiereAprobacion = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo ExcentoDoNotCopy.
		/// </summary>
		/// <value>El atributo ExcentoDoNotCopy.</value>
		public bool ExcentoDoNotCopy
		{
			get{ return _excentoDoNotCopy;}
			set{ _excentoDoNotCopy = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo IsPrecioDefault.
		/// </summary>
		/// <value>El atributo IsPrecioDefault.</value>
		public bool IsPrecioDefault
		{
			get{ return _isPrecioDefault;}
			set{ _isPrecioDefault = value;}
		}
		
	}
}