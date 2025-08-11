
using System;
using System.Data;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Lumini.BusinessEntities
{
    /// <summary>
    /// Entidad de negocio MaterialAcademico
    /// </summary>
    [Serializable]
    public class MaterialAcademico
    {
        int _id;
        int _numeroMaterial;
        int _version = 1;
        string _codigo;
        string _titulo;
        string _abstract;
        string _iSBN;
        string _empresaProtagonista;
        string _linkRelacionado;
        string _observaciones;
        string _tipoMaterial;
        int? _nroPaginas;
        int _tiempoProcesoPublicacion;
        short _alfabetizacion;
        object _documento;
        object _documentoPDF;
        object _documentoPersistente;
        DateTime? _fechaCambioEstado;
        DateTime? _fechaCatalogacionCopyright;
        DateTime? _fechaCreacion;
        DateTime? _fechaEscritura;
        DateTime? _fechaImpresionACES;
        DateTime? _fechaOcurrencia;
        DateTime? _fechaRevisionActualizacion;
        DateTime _fechaUltimaModificacion;
        int? _idCantidadEmpleados;
        int? _idCiudad;
        int? _idEstado;
        int? _idFacturacionAnual;
        int? _idFuenteContexto;
        int _idIdioma;
        int? _idIndustria;
        int _idOrigen = int.Parse(WebConfigEntity.GetValueByKay(KEYs.ID_ORIGEN_IAE));
        int? _idPais;
        int _idPersonaCreacion;
        int _idPersonaUltimaModificacion;
        int? _idRegion = int.Parse(WebConfigEntity.GetValueByKay(KEYs.VALOR_POR_DEFECTO_REGION));
        int _idTipoMaterial;
        int? _idTipoTituloAplicacion;
        bool _activo = bool.Parse(WebConfigEntity.GetValueByKay(KEYs.VALOR_POR_DEFECTO_ACTIVO));
        bool? _autorizacionEmpresaPI = bool.Parse(WebConfigEntity.GetValueByKay(KEYs.VALOR_POR_DEFECTO_AUTORIZACION_EMPRESA_PI));
        bool? _autorizacionEmpresaProfesor = bool.Parse(WebConfigEntity.GetValueByKay(KEYs.VALOR_POR_DEFECTO_AUTORIZACION_EMPRESA_PROF));
        bool? _autorizacionUsoPI = bool.Parse(WebConfigEntity.GetValueByKay(KEYs.VALOR_POR_DEFECTO_AUTORIZACION_USO_PI));
        bool? _autorizacionUsoProf;
        bool _materialProvisorio;
        bool? _resguardoObra = bool.Parse(WebConfigEntity.GetValueByKay(KEYs.VALOR_POR_DEFECTO_RESGUARDO_OBRA));
        bool? _resguardoTitulo = bool.Parse(WebConfigEntity.GetValueByKay(KEYs.VALOR_POR_DEFECTO_RESGUARDO_TITULO));
        bool? _tieneConvenio;
        byte[] _ts;
        string _catalogacion;
        DateTime? _fechaVto;
        List<AreaAcademica> _lAreaAcademica = new List<AreaAcademica>();
        List<PalabraClave> _lpalabraCalve = new List<PalabraClave>();
        List<Persona> _lpersonasDelegado = new List<Persona>();
        List<GrupoAcademico> _lgrupoAcademico = new List<GrupoAcademico>();
        List<Autoria> _lautoria = new List<Autoria>();
        List<string> _lautores = new List<string>();
        List<MaterialRelacionado> _lmaterialRelacionado = new List<MaterialRelacionado>();
        bool _sincronismoOk;
        int? _paginaDesde;
        int? _paginaHasta;
        string _documentoNombre;
        string _documentoExtension;
        DateTime? _documentoFechaUpload;
        int? _documentoTamano;
        int? _idPersonaUpload;
        bool _isVersionAnterior;
        bool _RegeneraDoc;
        object _foto;
        string _fotoExtension;
        string _url;
        bool _isDestacado = false;
        bool _isNovedad = false;
        bool _excluirNovedad;
        int _Cantidad = 0;
        DateTime? _fechaLlegadaPubManual;
        DateTime? _fechaLlegadaRegManual;
        bool? _Comercializable = false;

        /// <summary>
        /// Retorna o Asigna el atributo Id.
        /// </summary>
        /// <value>El atributo Id.</value>
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo NumeroMaterial.
        /// </summary>
        /// <value>El atributo NumeroMaterial.</value>
        public int NumeroMaterial
        {
            get { return _numeroMaterial; }
            set { _numeroMaterial = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo Version.
        /// </summary>
        /// <value>El atributo Version.</value>
        public int Version
        {
            get { return _version; }
            set { _version = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo Codigo.
        /// </summary>
        /// <value>El atributo Codigo.</value>
        public string Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo Titulo.
        /// </summary>
        /// <value>El atributo Titulo.</value>
        public string Titulo
        {
            get { return _titulo; }
            set { _titulo = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo Abstract.
        /// </summary>
        /// <value>El atributo Abstract.</value>
        public string Abstract
        {
            get { return (_abstract == null) ? string.Empty : _abstract; }
            set { _abstract = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo ISBN.
        /// </summary>
        /// <value>El atributo ISBN.</value>
        public string ISBN
        {
            get { return _iSBN; }
            set { _iSBN = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo EmpresaProtagonista.
        /// </summary>
        /// <value>El atributo EmpresaProtagonista.</value>
        public string EmpresaProtagonista
        {
            get { return _empresaProtagonista; }
            set { _empresaProtagonista = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo LinkRelacionado.
        /// </summary>
        /// <value>El atributo LinkRelacionado.</value>
        public string LinkRelacionado
        {
            get { return _linkRelacionado; }
            set { _linkRelacionado = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo Observaciones.
        /// </summary>
        public string Observaciones
        {
            get { return _observaciones; }
            set { _observaciones = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo NroPaginas.
        /// </summary>
        /// <value>El atributo NroPaginas.</value>
        public int? NroPaginas
        {
            get { return _nroPaginas; }
            set { _nroPaginas = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo TiempoProcesoPublicacion.
        /// </summary>
        /// <value>El atributo TiempoProcesoPublicacion.</value>
        public int TiempoProcesoPublicacion
        {
            get { return _tiempoProcesoPublicacion; }
            set { _tiempoProcesoPublicacion = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo Alfabetizacion.
        /// </summary>
        /// <value>El atributo Alfabetizacion.</value>
        public short Alfabetizacion
        {
            get { return _alfabetizacion; }
            set { _alfabetizacion = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo Documento.
        /// </summary>
        /// <value>El atributo Documento.</value>
        public object Documento
        {
            get { return _documento; }
            set { _documento = value; }
        }

        /// <summary>
        /// Retorno o Asigna el atributo DocumentoPDF
        /// </summary>
        public object DocumentoPDF
        {
            get { return _documentoPDF; }
            set { _documentoPDF = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo FechaCambioEstado.
        /// </summary>
        /// <value>El atributo FechaCambioEstado.</value>
        public DateTime? FechaCambioEstado
        {
            get { return _fechaCambioEstado; }
            set { _fechaCambioEstado = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo FechaCatalogacionCopyright.
        /// </summary>
        /// <value>El atributo FechaCatalogacionCopyright.</value>
        public DateTime? FechaCatalogacionCopyright
        {
            get { return _fechaCatalogacionCopyright; }
            set { _fechaCatalogacionCopyright = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo FechaCreacion.
        /// </summary>
        /// <value>El atributo FechaCreacion.</value>
        public DateTime? FechaCreacion
        {
            get { return _fechaCreacion; }
            set { _fechaCreacion = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo FechaEscritura.
        /// </summary>
        /// <value>El atributo FechaEscritura.</value>
        public DateTime? FechaEscritura
        {
            get { return _fechaEscritura; }
            set { _fechaEscritura = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo FechaImpresionACES.
        /// </summary>
        /// <value>El atributo FechaImpresionACES.</value>
        public DateTime? FechaImpresionACES
        {
            get { return _fechaImpresionACES; }
            set { _fechaImpresionACES = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo FechaOcurrencia.
        /// </summary>
        /// <value>El atributo FechaOcurrencia.</value>
        public DateTime? FechaOcurrencia
        {
            get { return _fechaOcurrencia; }
            set { _fechaOcurrencia = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo FechaRevisionActualizacion.
        /// </summary>
        /// <value>El atributo FechaRevisionActualizacion.</value>
        public DateTime? FechaRevisionActualizacion
        {
            get { return _fechaRevisionActualizacion; }
            set { _fechaRevisionActualizacion = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo FechaUltimaModificacion.
        /// </summary>
        /// <value>El atributo FechaUltimaModificacion.</value>
        public DateTime FechaUltimaModificacion
        {
            get { return _fechaUltimaModificacion; }
            set { _fechaUltimaModificacion = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo IdCantidadEmpleados.
        /// </summary>
        /// <value>El atributo IdCantidadEmpleados.</value>
        public int? IdCantidadEmpleados
        {
            get { return _idCantidadEmpleados; }
            set { _idCantidadEmpleados = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo IdCiudad.
        /// </summary>
        /// <value>El atributo IdCiudad.</value>
        public int? IdCiudad
        {
            get { return _idCiudad; }
            set { _idCiudad = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo IdEstado.
        /// </summary>
        /// <value>El atributo IdEstado.</value>
        public int? IdEstado
        {
            get { return (_idEstado == null) ? 0 : _idEstado; }
            set { _idEstado = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo IdFacturacionAnual.
        /// </summary>
        /// <value>El atributo IdFacturacionAnual.</value>
        public int? IdFacturacionAnual
        {
            get { return _idFacturacionAnual; }
            set { _idFacturacionAnual = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo IdFuenteContexto.
        /// </summary>
        /// <value>El atributo IdFuenteContexto.</value>
        public int? IdFuenteContexto
        {
            get { return _idFuenteContexto; }
            set { _idFuenteContexto = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo IdIdioma.
        /// </summary>
        /// <value>El atributo IdIdioma.</value>
        public int IdIdioma
        {
            get { return _idIdioma; }
            set { _idIdioma = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo IdIndustria.
        /// </summary>
        /// <value>El atributo IdIndustria.</value>
        public int? IdIndustria
        {
            get { return _idIndustria; }
            set { _idIndustria = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo IdOrigen.
        /// </summary>
        /// <value>El atributo IdOrigen.</value>
        public int IdOrigen
        {
            get { return _idOrigen; }
            set { _idOrigen = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo IdPais.
        /// </summary>
        /// <value>El atributo IdPais.</value>
        public int? IdPais
        {
            get { return _idPais; }
            set { _idPais = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo IdPersonaCreacion.
        /// </summary>
        /// <value>El atributo IdPersonaCreacion.</value>
        public int IdPersonaCreacion
        {
            get { return _idPersonaCreacion; }
            set { _idPersonaCreacion = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo IdPersonaUltimaModificacion.
        /// </summary>
        /// <value>El atributo IdPersonaUltimaModificacion.</value>
        public int IdPersonaUltimaModificacion
        {
            get { return _idPersonaUltimaModificacion; }
            set { _idPersonaUltimaModificacion = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo IdRegion.
        /// </summary>
        /// <value>El atributo IdRegion.</value>
        public int? IdRegion
        {
            get { return _idRegion; }
            set { _idRegion = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo IdTipoMaterial.
        /// </summary>
        /// <value>El atributo IdTipoMaterial.</value>
        public int IdTipoMaterial
        {
            get { return _idTipoMaterial; }
            set { _idTipoMaterial = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo IdTipoTituloAplicacion.
        /// </summary>
        /// <value>El atributo IdTipoTituloAplicacion.</value>
        public int? IdTipoTituloAplicacion
        {
            get { return _idTipoTituloAplicacion; }
            set { _idTipoTituloAplicacion = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo Activo.
        /// </summary>
        /// <value>El atributo Activo.</value>
        public bool Activo
        {
            get { return _activo; }
            set { _activo = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo AutorizacionEmpresaPI.
        /// </summary>
        /// <value>El atributo AutorizacionEmpresaPI.</value>
        public bool? AutorizacionEmpresaPI
        {
            get { return _autorizacionEmpresaPI; }
            set { _autorizacionEmpresaPI = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo AutorizacionEmpresaProfesor.
        /// </summary>
        /// <value>El atributo AutorizacionEmpresaProfesor.</value>
        public bool? AutorizacionEmpresaProfesor
        {
            get { return _autorizacionEmpresaProfesor; }
            set { _autorizacionEmpresaProfesor = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo AutorizacionUsoPI.
        /// </summary>
        /// <value>El atributo AutorizacionUsoPI.</value>
        public bool? AutorizacionUsoPI
        {
            get { return _autorizacionUsoPI; }
            set { _autorizacionUsoPI = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo AutorizacionUsoProf.
        /// </summary>
        /// <value>El atributo AutorizacionUsoProf.</value>
        public bool? AutorizacionUsoProf
        {
            get { return _autorizacionUsoProf; }
            set { _autorizacionUsoProf = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo MaterialProvisorio.
        /// </summary>
        /// <value>El atributo MaterialProvisorio.</value>
        public bool MaterialProvisorio
        {
            get { return _materialProvisorio; }
            set { _materialProvisorio = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo ResguardoObra.
        /// </summary>
        /// <value>El atributo ResguardoObra.</value>
        public bool? ResguardoObra
        {
            get { return _resguardoObra; }
            set { _resguardoObra = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo ResguardoTitulo.
        /// </summary>
        /// <value>El atributo ResguardoTitulo.</value>
        public bool? ResguardoTitulo
        {
            get { return _resguardoTitulo; }
            set { _resguardoTitulo = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo TieneConvenio.
        /// </summary>
        /// <value>El atributo TieneConvenio.</value>
        public bool? TieneConvenio
        {
            get { return (_tieneConvenio == null) ? false : _tieneConvenio; }
            set { _tieneConvenio = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo Ts.
        /// </summary>
        /// <value>El atributo Ts.</value>
        public byte[] Ts
        {
            get { return _ts; }
            set { _ts = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo Catalogacion.
        /// </summary>
        /// <value>El atributo Catalogacion.</value>
        public string Catalogacion
        {
            get { return _catalogacion; }
            set { _catalogacion = value; }
        }


        /// <summary>
        /// Retorna o Asigna el atributo FechaVto.
        /// </summary>
        /// <value>El atributo FechaVto.</value>
        public DateTime? FechaVto
        {
            get { return _fechaVto; }
            set { _fechaVto = value; }
        }

        /// <summary>
        /// Retorna o asigna AreasAcademicas el Material Academico
        /// </summary>
        public List<AreaAcademica> AreasAcademicas
        {
            get { return _lAreaAcademica; }
            set { _lAreaAcademica = value; }
        }

        /// <summary>
        /// Retorno o asigna Palabras Claves al Material Academico
        /// </summary>
        public List<PalabraClave> PalabrasClaves
        {
            get { return _lpalabraCalve; }
            set { _lpalabraCalve = value; }
        }

        /// <summary>
        /// Retorna o asigna personas al material academico
        /// </summary>
        public List<Persona> PersonasDelegado
        {
            get { return _lpersonasDelegado; }
            set { _lpersonasDelegado = value; }
        }

        /// <summary>
        /// Retorna o asigna Grupos Academicos al Material Academico
        /// </summary>
        public List<GrupoAcademico> GruposAcademicos
        {
            get { return _lgrupoAcademico; }
            set { _lgrupoAcademico = value; }
        }

        /// <summary>
        /// Retorna o asigna las autorias
        /// </summary>
        public List<Autoria> Autorias
        {
            get { return _lautoria; }
            set { _lautoria = value; }
        }

        public List<string> Autores
        {
            get { return (List<string>)_lautores; }
            set { _lautores = value; }
        }

        /// <summary>
        /// Retorno o asigna el atributo SincronismoOk
        /// </summary>
        public bool SincronismoOk
        {
            get { return _sincronismoOk; }
            set { _sincronismoOk = value; }
        }

        /// <summary>
        /// Retorno o asigna el atributo página desde
        /// </summary>
        public int? PaginaDesde
        {
            get { return _paginaDesde; }
            set { _paginaDesde = value; }
        }

        /// <summary>
        /// Retorno o asigna el atributo página hasta
        /// </summary>
        public int? PaginaHasta
        {
            get { return _paginaHasta; }
            set { _paginaHasta = value; ; }
        }

        /// <summary>
        /// Retorno o asigna el atributo MaterialRelacionado
        /// </summary>
        public List<MaterialRelacionado> MaterialRelacionado
        {
            get { return _lmaterialRelacionado; }
            set { _lmaterialRelacionado = value; }
        }

        /// <summary>
        /// Retorno o asigna el atributo Documento Nombre
        /// </summary>
        public string DocumentoNombre
        {
            get { return _documentoNombre; }
            set { _documentoNombre = value; }
        }

        /// <summary>
        /// Retorno o asigna el atributo DocumentoExtension
        /// </summary>
        public string DocumentoExtension
        {
            get { return _documentoExtension; }
            set { _documentoExtension = value; }
        }

        /// <summary>
        /// Retorno o asigna el atributo DocumentoFechaUpload
        /// </summary>
        public DateTime? DocumentoFechaUpload
        {
            get { return _documentoFechaUpload; }
            set { _documentoFechaUpload = value; }
        }

        /// <summary>
        /// Retorno o asigna el atributo DocumentoTamaño
        /// </summary>
        public int? DocumentoTamano
        {
            get { return _documentoTamano; }
            set { _documentoTamano = value; }
        }

        /// <summary>
        /// Retorno o asigna el atributo Id_Persona_Upload
        /// </summary>
        public int? Id_Persona_Upload
        {
            get { return _idPersonaUpload; }
            set { _idPersonaUpload = value; }
        }

        /// <summary>
        /// Retorno o asigna el atributo isVersionAnterior
        /// </summary>       
        public bool IsVersionAnterior
        {
            get { return (_isVersionAnterior == null) ? false : _isVersionAnterior; }
            set { _isVersionAnterior = value; }
        }

        /// <summary>
        /// Retorno o asigna RegeneraDoc
        /// </summary>
        public bool RegeneraDoc
        {
            get { return _RegeneraDoc; }
            set { _RegeneraDoc = value; }
        }

        /// <summary>
        /// Retorno o asigno el atributo Foto
        /// </summary>
        public object Foto
        {
            get { return _foto; }
            set { _foto = value; }
        }

        /// <summary>
        /// Retorno o asigno el atributo FotoExtension
        /// </summary>
        public string FotoExtension
        {
            get { return _fotoExtension; }
            set { _fotoExtension = value; }
        }

        /// <summary>
        /// Retorno o asigno el atributo URL
        /// </summary>
        public string URL
        {
            get { return _url; }
            set { _url = value; }
        }

        /// <summary>
        /// Retorno o asigno el atributo IsDestacado
        /// </summary>
        public bool IsDestacado
        {
            get { return _isDestacado; }
            set { _isDestacado = value; }
        }

        /// <summary>
        /// Retorno o asigno el atributo IsNovedad
        /// </summary>
        public bool IsNovedad
        {
            get { return _isNovedad; }
            set { _isNovedad = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo ExcluirNovedad
        /// </summary>
        public bool ExcluirNovedad
        {
            get { return _excluirNovedad; }
            set { _excluirNovedad = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo DocumentoPersistente
        /// </summary>
        public object DocumentoPersistente
        {
            get { return _documentoPersistente; }
            set { _documentoPersistente = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo Tipo Material
        /// </summary>
        public string TipoMaterial
        {
            get { return _tipoMaterial; }
            set { _tipoMaterial = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo Cantidad
        /// </summary>
        public int Cantidad
        {
            get { return _Cantidad; }
            set { _Cantidad = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo FechaCatalogacionCopyright.
        /// </summary>
        /// <value>El atributo FechaCatalogacionCopyright.</value>
        public DateTime? FechaLlegadaPubManual
        {
            get { return _fechaLlegadaPubManual; }
            set { _fechaLlegadaPubManual = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo FechaCatalogacionCopyright.
        /// </summary>
        /// <value>El atributo FechaCatalogacionCopyright.</value>
        public DateTime? FechaLlegadaRegManual
        {
            get { return _fechaLlegadaRegManual; }
            set { _fechaLlegadaRegManual = value; }
        }

        public bool? Comercializable
        {
            get { return (_Comercializable == null) ? false : _Comercializable; }
            set { _Comercializable = value; }
        }
    }
}
