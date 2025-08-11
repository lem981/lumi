
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio UsuarioIAEPublishing
  /// </summary>
	[Serializable]
	public class UsuarioIAEPublishing : BusinessEntityComponent
	{
		int _id;
		string _usuarioLogin;
		string _usuarioPassword;
		DateTime _usuarioFechaUltimaModPass;
		string _usuarioNombre;
		string _usuarioSegundoNombre;
		string _usuarioApellido;
		string _usuarioIniciales;
		string _usuarioEmail;
		string _usuarioEmailAlternativo;
		string _usuarioTelefono;
		string _usuarioCelular;
        bool _aprobado_IAEP;
		bool _usuarioActivo;
		bool _usuarioBloqueado;
		int _usuarioCantIntentosFallidos;
		bool _excentoDoNotCopy;
		int _idTipoDocumento;
		string _numeroDocumento;
		int _idTipoUsuario;
		bool _pagoDiferido;
		string _restoParametrosSeguridad;
		string _usuarioUsuarioNT;
        int _genero;
        string _escuela;
        string _facultad;
        string _cargo;
        string _paginaWeb;
        bool _isPorfesor;
	

		
		/// <summary>
		/// Retorna o Asigna el atributo UsuarioId.
		/// </summary>
		/// <value>El atributo UsuarioId.</value>
		public int Id
		{
			get{ return _id;}
            set { _id = value; }
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo UsuarioLogin.
		/// </summary>
		/// <value>El atributo UsuarioLogin.</value>
		public string UsuarioLogin
		{
			get{ return _usuarioLogin;}
			set{ _usuarioLogin = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo UsuarioPassword.
		/// </summary>
		/// <value>El atributo UsuarioPassword.</value>
		public string UsuarioPassword
		{
			get{ return _usuarioPassword;}
			set{ _usuarioPassword = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo UsuarioFechaUltimaModPass.
		/// </summary>
		/// <value>El atributo UsuarioFechaUltimaModPass.</value>
		public DateTime UsuarioFechaUltimaModPass
		{
			get{ return _usuarioFechaUltimaModPass;}
			set{ _usuarioFechaUltimaModPass = value;}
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
		/// Retorna o Asigna el atributo UsuarioSegundoNombre.
		/// </summary>
		/// <value>El atributo UsuarioSegundoNombre.</value>
		public string UsuarioSegundoNombre
		{
			get{ return _usuarioSegundoNombre;}
			set{ _usuarioSegundoNombre = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo UsuarioApellido.
		/// </summary>
		/// <value>El atributo UsuarioApellido.</value>
		public string UsuarioApellido
		{
			get{ return _usuarioApellido;}
			set{ _usuarioApellido = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo UsuarioIniciales.
		/// </summary>
		/// <value>El atributo UsuarioIniciales.</value>
		public string UsuarioIniciales
		{
			get{ return _usuarioIniciales;}
			set{ _usuarioIniciales = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo UsuarioEmail.
		/// </summary>
		/// <value>El atributo UsuarioEmail.</value>
		public string UsuarioEmail
		{
			get{ return _usuarioEmail;}
			set{ _usuarioEmail = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo UsuarioEmailAlternativo.
		/// </summary>
		/// <value>El atributo UsuarioEmailAlternativo.</value>
		public string UsuarioEmailAlternativo
		{
			get{ return _usuarioEmailAlternativo;}
			set{ _usuarioEmailAlternativo = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo UsuarioTelefono.
		/// </summary>
		/// <value>El atributo UsuarioTelefono.</value>
		public string UsuarioTelefono
		{
			get{ return _usuarioTelefono;}
			set{ _usuarioTelefono = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo UsuarioCelular.
		/// </summary>
		/// <value>El atributo UsuarioCelular.</value>
		public string UsuarioCelular
		{
			get{ return _usuarioCelular;}
			set{ _usuarioCelular = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo UsuarioConAcceso.
		/// </summary>
		/// <value>El atributo UsuarioConAcceso.</value>
		public bool AprobadoPorPublishing
		{
			get{ return _aprobado_IAEP;}
			set{ _aprobado_IAEP = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo UsuarioActivo.
		/// </summary>
		/// <value>El atributo UsuarioActivo.</value>
		public bool UsuarioActivo
		{
			get{ return _usuarioActivo;}
			set{ _usuarioActivo = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo UsuarioBloqueado.
		/// </summary>
		/// <value>El atributo UsuarioBloqueado.</value>
		public bool UsuarioBloqueado
		{
			get{ return _usuarioBloqueado;}
			set{ _usuarioBloqueado = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo UsuarioCantIntentosFallidos.
		/// </summary>
		/// <value>El atributo UsuarioCantIntentosFallidos.</value>
		public int UsuarioCantIntentosFallidos
		{
			get{ return _usuarioCantIntentosFallidos;}
			set{ _usuarioCantIntentosFallidos = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo RegionId.
		/// </summary>
		/// <value>El atributo RegionId.</value>
		public bool ExcentoDoNotCopy
		{
			get{ return _excentoDoNotCopy;}
			set{ _excentoDoNotCopy = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo IdTipoDocumento.
		/// </summary>
		/// <value>El atributo IdTipoDocumento.</value>
		public int IdTipoDocumento
		{
			get{ return _idTipoDocumento;}
			set{ _idTipoDocumento = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo NumeroDocumento.
		/// </summary>
		/// <value>El atributo NumeroDocumento.</value>
		public string NumeroDocumento
		{
			get{ return _numeroDocumento;}
			set{ _numeroDocumento = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo IdTipoUsuario.
		/// </summary>
		/// <value>El atributo IdTipoUsuario.</value>
		public int IdTipoUsuario
		{
			get{ return _idTipoUsuario;}
			set{ _idTipoUsuario = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo PagoDiferido.
		/// </summary>
		/// <value>El atributo PagoDiferido.</value>
		public bool PagoDiferido
		{
			get{ return _pagoDiferido;}
			set{ _pagoDiferido = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo RestoParametrosSeguridad.
		/// </summary>
		/// <value>El atributo RestoParametrosSeguridad.</value>
		public string RestoParametrosSeguridad
		{
			get{ return _restoParametrosSeguridad;}
			set{ _restoParametrosSeguridad = value;}
		}

		/// <summary>
		/// Retorna o Asigna el atributo UsuarioUsuarioNT.
		/// </summary>
		/// <value>El atributo UsuarioUsuarioNT.</value>
		public string UsuarioUsuarioNT
		{
			get{ return _usuarioUsuarioNT;}
			set{ _usuarioUsuarioNT = value;}
		}

        /// <summary>
        /// Retorna o asigna el atributo Genero
        /// </summary>
        public int Genero
        {
            get { return _genero; }
            set { _genero = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo Escuela
        /// </summary>
        public string Escuela
        {
            get { return _escuela; }
            set { _escuela = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo Facultad
        /// </summary>
        public string Facultad
        {
            get { return _facultad; }
            set { _facultad = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo Cargo
        /// </summary>
        public string Cargo
        {
            get { return _cargo; }
            set { _cargo = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo PaginaWeb
        /// </summary>
        public string PaginaWeb
        {
            get { return _paginaWeb; }
            set { _paginaWeb = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo IsProfesor
        /// </summary>
        public bool IsProfesor
        {
            get { return (_isPorfesor ==null)? false:_isPorfesor; }
            set { _isPorfesor = value; }
        }
        
	}
}