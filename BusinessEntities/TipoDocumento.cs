
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio TipoDocumento
  /// </summary>
	[Serializable]
    public class TipoDocumento : BusinessEntityComponent
	{
		int _id;
		string _nombre;
        string _acronimoActiveDirectory;
		

		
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

        /// <summary>
        /// Retorna o asigna el atributo AcronimoActiveDirectory
        /// </summary>
        /// <value>El atributo Nombre</value>
        public string AcronimoActiveDirectory
        {
            get { return _acronimoActiveDirectory; }
            set { _acronimoActiveDirectory = value; }
        }
		
	}
}