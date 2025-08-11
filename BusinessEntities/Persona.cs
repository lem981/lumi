
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio Persona
  /// </summary>
	[Serializable]
    public class Persona 
	{
		int _id;
		string _cUIL;
		string _primerNombre;
		string _segundoNombre;
        string _apellidos;
        int? _idTipoDocumento;
        int _idPais;
        int _sexo;
        int? _idDear;
        string _documento;
        string _procedencia;
        string _email;
        bool _sincronismoOk;
        string _usuarioNT;
		byte[] _ts;
        bool _is_academico;
        DateTime? _fechaNacimiento;

		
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
		/// Retorna o Asigna el atributo CUIL.
		/// </summary>
		/// <value>El atributo CUIL.</value>
		public string CUIL
		{
			get{ return _cUIL;}
			set{ _cUIL = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo PrimerNombre.
		/// </summary>
		/// <value>El atributo PrimerNombre.</value>
		public string PrimerNombre
		{
			get{ return _primerNombre;}
			set{ _primerNombre = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo SegundoNombre.
		/// </summary>
		/// <value>El atributo SegundoNombre.</value>
		public string SegundoNombre
		{
			get{ return _segundoNombre;}
			set{ _segundoNombre = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo Apellidos.
		/// </summary>
		/// <value>El atributo Apellidos.</value>
		public string Apellidos
		{
			get{ return _apellidos;}
			set{ _apellidos = value;}
		}
		
		/// <summary>
        /// Retorna o Asigna el atributo idTipoDocumento.
		/// </summary>
        /// <value>El atributo idTipoDocumento.</value>
        public int? idTipoDocumento
		{
            get { return _idTipoDocumento; }
            set { _idTipoDocumento = value; }
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo Documento.
		/// </summary>
		/// <value>El atributo Documento.</value>
		public string Documento
		{
            get { return _documento; }
            set { _documento = value; }
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo Procedencia.
		/// </summary>
        /// <value>El atributo Procedencia.</value>
        public string Procedencia
		{
            get { return _procedencia; }
            set { _procedencia = value; }
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo Email.
		/// </summary>
		/// <value>El atributo Email.</value>
		public string Email
		{
			get{ return _email;}
			set{ _email = value;}
		}

        /// <summary>
        /// Retorna o Asigna el atributo sincronismoOk
        /// </summary>
        public bool SincronismoOk
        {
            get { return _sincronismoOk; }
            set { _sincronismoOk = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo UsuarioNT.
        /// </summary>
        /// <value>El atributo UsuarioNT.</value>
        public string UsuarioNT
        {
            get { return (_usuarioNT==null)?string.Empty:_usuarioNT; }
            set { _usuarioNT = value; }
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
        /// Retorna o Asigna el Academico
        /// </summary>
        public bool Academico
        {
            get { return _is_academico; }
            set { _is_academico = value; }
        }

        /// <summary>
        /// Retorna o Asigna el FechaNacimiento
        /// </summary>
        public DateTime? FechaNacimiento {
            get { return _fechaNacimiento; }
            set { _fechaNacimiento = value; }
        }

        /// <summary>
        /// Retorna o Asigna el Sexo
        /// </summary>
        public int Sexo
        {
            get { return _sexo; }
            set { _sexo = value; }
        }

        /// <summary>
        /// Retorno o asigna el idPais
        /// </summary>
        public int IdPais
        {
            get { return _idPais; }
            set { _idPais = value; }

        }

        /// <summary>
        /// Retorna o Asigna el atributo _idDear
        /// </summary>
        public int? Id_Dear
        {
            get { return _idDear; }
            set { _idDear = value; }
        }
    }
}