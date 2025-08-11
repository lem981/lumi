
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio MaterialAcademicoMencion
  /// </summary>
	[Serializable]
	public class MaterialAcademicoMencion : BusinessEntityComponent
	{
		int _idMaterialAcademico;
		int _idPersona;
		int _idMencion;
		DateTime _fecha;
		bool? _contratoFirmadoCheckProf;
		string _observaciones;
		bool? _contratoFirmadoCheckPI;
		int? _orden;
        int? _idDear;
		

		
		/// <summary>
		/// Retorna o Asigna el atributo IdMaterialAcademico.
		/// </summary>
		/// <value>El atributo IdMaterialAcademico.</value>
		public int IdMaterialAcademico
		{
			get{ return _idMaterialAcademico;}
			set{ _idMaterialAcademico = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo IdPersona.
		/// </summary>
		/// <value>El atributo IdPersona.</value>
		public int IdPersona
		{
			get{ return _idPersona;}
			set{ _idPersona = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo IdMencion.
		/// </summary>
		/// <value>El atributo IdMencion.</value>
		public int IdMencion
		{
			get{ return _idMencion;}
			set{ _idMencion = value;}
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
		/// Retorna o Asigna el atributo ContratoFirmadoCheckProf.
		/// </summary>
		/// <value>El atributo ContratoFirmadoCheckProf.</value>
		public bool? ContratoFirmadoCheckProf
		{
            get { return (_contratoFirmadoCheckProf == null) ? false : _contratoFirmadoCheckProf; }
			set{ _contratoFirmadoCheckProf = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo Observaciones.
		/// </summary>
		/// <value>El atributo Observaciones.</value>
		public string Observaciones
		{
			get{ return _observaciones;}
			set{ _observaciones = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo ContratoFirmadoCheckPI.
		/// </summary>
		/// <value>El atributo ContratoFirmadoCheckPI.</value>
		public bool? ContratoFirmadoCheckPI
		{
			get{ return (_contratoFirmadoCheckPI==null)?false:_contratoFirmadoCheckPI;}
			set{ _contratoFirmadoCheckPI = value;}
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