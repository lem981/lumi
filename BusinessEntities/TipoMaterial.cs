
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio TipoMaterial
  /// </summary>
	[Serializable]
	public class TipoMaterial : BusinessEntityComponent
	{
		int _id;
		string _descripcion;
		string _descripcionCorta;
		int? _cedeDerechos;
		int? _piePagina;
		int? _iSBN;
		bool _materialProvisorio;
		bool _publishing;
		bool _sIPLAC;
		byte[] _ts;
		string _descripcionIngles;
        string _descripcionPortugues;
		bool _lumini;
        bool _docOblig;
        bool _excluyeNovedad;
        bool _isGeneroMasculino;

		

		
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
		/// Retorna o Asigna el atributo DescripcionCorta.
		/// </summary>
		/// <value>El atributo DescripcionCorta.</value>
		public string DescripcionCorta
		{
			get{ return _descripcionCorta;}
			set{ _descripcionCorta = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo CedeDerechos.
		/// </summary>
		/// <value>El atributo CedeDerechos.</value>
		public int? CedeDerechos
		{
			get{ return _cedeDerechos;}
			set{ _cedeDerechos = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo PiePagina.
		/// </summary>
		/// <value>El atributo PiePagina.</value>
		public int? PiePagina
		{
			get{ return _piePagina;}
			set{ _piePagina = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo ISBN.
		/// </summary>
		/// <value>El atributo ISBN.</value>
		public int? ISBN
		{
			get{ return _iSBN;}
			set{ _iSBN = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo MaterialProvisorio.
		/// </summary>
		/// <value>El atributo MaterialProvisorio.</value>
		public bool MaterialProvisorio
		{
			get{ return _materialProvisorio;}
			set{ _materialProvisorio = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo Publishing.
		/// </summary>
		/// <value>El atributo Publishing.</value>
		public bool Publishing
		{
			get{ return _publishing;}
			set{ _publishing = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo SIPLAC.
		/// </summary>
		/// <value>El atributo SIPLAC.</value>
		public bool SIPLAC
		{
			get{ return _sIPLAC;}
			set{ _sIPLAC = value;}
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
		
		/// <summary>
		/// Retorna o Asigna el atributo DescripcionIngles.
		/// </summary>
		/// <value>El atributo DescripcionIngles.</value>
		public string DescripcionIngles
		{
			get{ return _descripcionIngles;}
			set{ _descripcionIngles = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo DescripcionIngles.
		/// </summary>
		/// <value>El atributo DescripcionIngles.</value>
        public string DescripcionPortugues
		{
            get { return _descripcionPortugues; }
            set { _descripcionPortugues = value; }
		}

        
		/// <summary>
		/// Retorna o Asigna el atributo Lumini.
		/// </summary>
		/// <value>El atributo Lumini.</value>
		public bool Lumini
		{
			get{ return _lumini;}
			set{ _lumini = value;}
		}

        /// <summary>
        /// Retorna o asigna el atributo DocOblig
        /// </summary>
        public bool DocOblig
        {
            get { return _docOblig; }
            set { _docOblig = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo ExcluyeNovedad
        /// </summary>
        public bool ExcluyeNovedad
        {
            get { return _excluyeNovedad; }
            set { _excluyeNovedad = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo isGeneroMasculino
        /// </summary>
        public bool isGeneroMasculino
        {
            get { return  _isGeneroMasculino; }
            set{ _isGeneroMasculino = value;}
        }
	}
}