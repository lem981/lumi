
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio AuditoriaNegocio
  /// </summary>
	[Serializable]
	public class AuditoriaNegocio : BusinessEntityComponent
	{
		int _id;
		int _idObjeto;
		int _idDatoNegocio;
		string _propiedad;
		string _estado;
		DateTime _fecha;
		string _usuarioNT;
		string _usuarioNombre;
		string _valorAnterior;
		string _valorNuevo;
		

		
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
		/// Retorna o Asigna el atributo IdObjeto.
		/// </summary>
		/// <value>El atributo IdObjeto.</value>
		public int IdObjeto
		{
			get{ return _idObjeto;}
			set{ _idObjeto = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo IdDatoNegocio.
		/// </summary>
		/// <value>El atributo IdDatoNegocio.</value>
		public int IdDatoNegocio
		{
			get{ return _idDatoNegocio;}
			set{ _idDatoNegocio = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo Propiedad.
		/// </summary>
		/// <value>El atributo Propiedad.</value>
		public string Propiedad
		{
			get{ return _propiedad;}
			set{ _propiedad = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo Estado.
		/// </summary>
		/// <value>El atributo Estado.</value>
		public string Estado
		{
			get{ return _estado;}
			set{ _estado = value;}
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
		/// Retorna o Asigna el atributo UsuarioNT.
		/// </summary>
		/// <value>El atributo UsuarioNT.</value>
		public string UsuarioNT
		{
			get{ return _usuarioNT;}
			set{ _usuarioNT = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo UsuarioNombre.
		/// </summary>
		/// <value>El atributo UsuarioNombre.</value>
		public string UsuarioNombre
		{
			get{ return _usuarioNombre;}
			set{ _usuarioNombre = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo ValorAnterior.
		/// </summary>
		/// <value>El atributo ValorAnterior.</value>
		public string ValorAnterior
		{
			get{ return _valorAnterior;}
			set{ _valorAnterior = value;}
		}
		
		
		/// <summary>
		/// Retorna o Asigna el atributo ValorNuevo.
		/// </summary>
		/// <value>El atributo ValorNuevo.</value>
		public string ValorNuevo
		{
			get{ return _valorNuevo;}
			set{ _valorNuevo = value;}
		}
		
		
	}
}