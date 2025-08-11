
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio HistoriaUsuario
  /// </summary>
	[Serializable]
	public class HistoriaUsuario : BusinessEntityComponent
	{
		short _id;
		int _usuarioId;
		string _password;
		DateTime? _fechaCreacion;
		

		
		/// <summary>
		/// Retorna o Asigna el atributo Id.
		/// </summary>
		/// <value>El atributo Id.</value>
		public short Id
		{
			get{ return _id;}
			set{ _id = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo UsuarioId.
		/// </summary>
		/// <value>El atributo UsuarioId.</value>
		public int UsuarioId
		{
			get{ return _usuarioId;}
			set{ _usuarioId = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo Password.
		/// </summary>
		/// <value>El atributo Password.</value>
		public string Password
		{
			get{ return _password;}
			set{ _password = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo FechaCreacion.
		/// </summary>
		/// <value>El atributo FechaCreacion.</value>
		public DateTime? FechaCreacion
		{
			get{ return _fechaCreacion;}
			set{ _fechaCreacion = value;}
		}
		
	}
}