
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio Funcion
  /// </summary>
	[Serializable]
	public class Funcion : BusinessEntityComponent
	{
		int _iD;
		string _nombre;
		string _referencia;
		int? _padreID;
		bool _esMenu;
		short? _nivelMenu;
		byte[] _tS;
		int? _orden;
		

		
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
		/// Retorna o Asigna el atributo Referencia.
		/// </summary>
		/// <value>El atributo Referencia.</value>
		public string Referencia
		{
			get{ return _referencia;}
			set{ _referencia = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo PadreId.
		/// </summary>
		/// <value>El atributo PadreId.</value>
		public int? PadreId
		{
			get{ return _padreID;}
			set{ _padreID = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo EsMenu.
		/// </summary>
		/// <value>El atributo EsMenu.</value>
		public bool EsMenu
		{
			get{ return _esMenu;}
			set{ _esMenu = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo NivelMenu.
		/// </summary>
		/// <value>El atributo NivelMenu.</value>
		public short? NivelMenu
		{
			get{ return _nivelMenu;}
			set{ _nivelMenu = value;}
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
		
		/// <summary>
		/// Retorna o Asigna el atributo Orden.
		/// </summary>
		/// <value>El atributo Orden.</value>
		public int? Orden
		{
			get{ return _orden;}
			set{ _orden = value;}
		}
		
	}
}