
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio RolFuncion
  /// </summary>
	[Serializable]
	public class RolFuncion : BusinessEntityComponent
	{
		int _iD;
		int _rolID;
		int _funcionID;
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
		/// Retorna o Asigna el atributo RolId.
		/// </summary>
		/// <value>El atributo RolId.</value>
		public int RolId
		{
			get{ return _rolID;}
			set{ _rolID = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo FuncionId.
		/// </summary>
		/// <value>El atributo FuncionId.</value>
		public int FuncionId
		{
			get{ return _funcionID;}
			set{ _funcionID = value;}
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