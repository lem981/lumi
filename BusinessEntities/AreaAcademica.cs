
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio AreaAcademica
  /// </summary>
	[Serializable]
    public class AreaAcademica
	{
		int _id = 0;
		string _descripcionCorta;
		string _descripcionInterna;
		string _descripcionExterna;
        string _descripcionExtIngles;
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
		/// Retorna o Asigna el atributo DescripcionInterna.
		/// </summary>
		/// <value>El atributo DescripcionInterna.</value>
		public string DescripcionInterna
		{
			get{ return _descripcionInterna;}
			set{ _descripcionInterna = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo DescripcionExterna.
		/// </summary>
		/// <value>El atributo DescripcionExterna.</value>
		public string DescripcionExterna
		{
			get{ return _descripcionExterna;}
			set{ _descripcionExterna = value;}
		}

        /// <summary>
        /// Retorna o asigna DescripcionIngles
        /// </summary>
        public string DescripcionIngles
        {
            get { return _descripcionExtIngles; }
            set { _descripcionExtIngles = value; }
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