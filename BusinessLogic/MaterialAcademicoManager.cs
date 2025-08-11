using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
    /// <summary>
    /// Logica de negocio para la entidad MaterialAcademico
    /// </summary>
    public class MaterialAcademicoManager : MaterialAcademicoValidationLogic
    {
        private MaterialAcademicoDataAccess _materialAcademicoDataAccess = new MaterialAcademicoDataAccess();

        /// <summary>
        /// Retorno el material personalizado para sharePoint
        /// </summary>
        /// <param name="idMaterial"></param>
        /// <param name="isIngles"></param>
        /// <param name="idUsuarioIAEPublishing"></param>
        /// <returns></returns>
        public DataSet GetMaterialAcademicoSharePoint(object idMaterial, object isIngles, int idUsuarioIAEPublishing)
        { 
            int _idTN = int.Parse(WebConfigEntity.GetValueByKay(KEYs.TEACHING_NOTE_TIPO_MATERIAL_ID).ToString());
            int _idAutor = int.Parse(WebConfigEntity.GetValueByKay(KEYs.ID_MENCION_AUTOR).ToString());
            int _idEstado = (int) EnumEstadosDeProcesos.Estados.Publicado;

            return (new MaterialAcademicoDataAccess()).GetMaterialAcademicoSharePoint(_idTN, isIngles, _idAutor, idMaterial, _idEstado, true,idUsuarioIAEPublishing );
        }

        /// <summary>
        /// Retorna un objeto <see cref="MaterialAcademico"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="MaterialAcademico" /></param>
        /// <returns>Un objeto <see cref="MaterialAcademico"/>.</returns>
        public MaterialAcademico Get(int id)
        {
            return this._materialAcademicoDataAccess.Get(id); ;
        }

        /// <summary>
        /// Retorno los materiales academicos con el mismo número de versión
        /// </summary>
        /// <param name="idMaterialAcademico"></param>
        /// <returns></returns>
        public List<MaterialAcademico> GetVersiones(int idMaterialAcademico)
        {
            return (new MaterialAcademicoDataAccess()).GetVersiones(idMaterialAcademico);
        }

        /// <summary>
        /// Retorna las areas no asignadas al material academico
        /// </summary>
        /// <param name="materialAcademico_areasAcademicas"></param>
        /// <returns></returns>
        public List<AreaAcademica> GetAreaAcademicoNoAsignadas(List<AreaAcademica> materialAcademico_areasAcademicas)
        {
            var _result = from AA in (new AreaAcademicaManejador()).GetList()
                          where (from o in materialAcademico_areasAcademicas where o.Id == AA.Id select o).Count() == 0
                          orderby AA.DescripcionInterna ascending
                          select AA;

            return _result.Cast<AreaAcademica>().ToList();
        }

        /// <summary>
        /// Retorno los grupos academicos no asignados al meterias academico
        /// </summary>
        /// <param name="meterialAcademico_grupoAcademicos"></param>
        /// <returns></returns>
        public List<GrupoAcademico> GetGruposAcademicosNoAsignados(List<GrupoAcademico> meterialAcademico_grupoAcademicos)
        {
            var _result = from GA in (new GrupoAcademicoManager()).GetList()
                          where (from o in meterialAcademico_grupoAcademicos where o.Id == GA.Id select o).Count() == 0
                          select GA;

            return _result.Cast<GrupoAcademico>().ToList();
        }

        /// <summary>
        /// Retorno las palabras claves no asignadas al  meterial academico
        /// </summary>
        /// <param name="materialAcademico_palabraClaves"></param>
        /// <returns></returns>
        public List<PalabraClave> GetPalabraClaveNoAsignadas(List<PalabraClave> materialAcademico_palabraClaves)
        {
            var _result = from PC in (new PalabraClaveManager()).GetList()
                          where (from o in materialAcademico_palabraClaves where o.Id == PC.Id select o).Count() == 0
                          select PC;

            return _result.Cast<PalabraClave>().ToList();
        }

        /// <summary>
        /// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as MaterialAcademico.
        /// </summary>
        /// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
        public ICollection<MaterialAcademico> List()
        {
            return this._materialAcademicoDataAccess.List();
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as MaterialAcademico.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<MaterialAcademico> GetList()
        {
            return this._materialAcademicoDataAccess.GetList();
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as MaterialAcademico.
        /// insertando en la coleccion el objeto pasado por parametro
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<MaterialAcademico> GetList(string value, string text)
        {
            return this._materialAcademicoDataAccess.GetList(value, text);
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as MaterialAcademico.
        /// insertando en la coleccion el objeto que represeanta el item todos seleccionados
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<MaterialAcademico> GetListWithAllItem()
        {
            return this._materialAcademicoDataAccess.GetList("-1", "<Todos>");
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as MaterialAcademico.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<MaterialAcademico> GetList(string valueMember, string displayMember, string value, string text)
        {
            _materialAcademicoDataAccess.displayMember = displayMember;
            _materialAcademicoDataAccess.valueMember = valueMember;
            return this._materialAcademicoDataAccess.GetList(value, text);
        }

        /// <summary>
        /// Retorna un objeto <see cref="DataSet"/>, con todos los/as MaterialAcademico.
        /// </summary>
        /// <returns>Un objeto <see cref="DataSet"/>.</returns>
        public DataSet GetDataSet()
        {
            return this._materialAcademicoDataAccess.GetDataSet();
        }

        /// <summary>
        /// Inserta un objeto <see cref="MaterialAcademico"/> en la base de datos.
        /// <seealso cref="Update"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="materialAcademico">El objeto <see cref="MaterialAcademico"/> a insertar.</param>
        public void Insert(MaterialAcademico materialAcademico, string userName, string userNT)
        {                              
            try
            {
                ValidatinLogic(materialAcademico);

                this._materialAcademicoDataAccess.Insert(materialAcademico);
                SaveAreaAcademica(materialAcademico);
                SavePalabraClave(materialAcademico);
                SaveGrupoAcademico(materialAcademico);
                SaveDelegado(materialAcademico);
                SaveAutoria(materialAcademico);
                SaveMaterialRelacion(materialAcademico);                

                //Audito
                MaterialAcademico _maPersistente = new MaterialAcademico(); _maPersistente.Id = 0;
                Auditoria.Auditar.AuditarObject(materialAcademico, _maPersistente, userName, userNT);
                Auditoria.Auditar.AuditarList(materialAcademico.AreasAcademicas.Cast<object>().ToList(), _maPersistente.AreasAcademicas.Cast<object>().ToList(), materialAcademico, userName, userNT);
                Auditoria.Auditar.AuditarList(materialAcademico.PalabrasClaves.Cast<object>().ToList(), _maPersistente.PalabrasClaves.Cast<object>().ToList(), materialAcademico, userName, userNT);
                Auditoria.Auditar.AuditarList(materialAcademico.GruposAcademicos.Cast<object>().ToList(), _maPersistente.GruposAcademicos.Cast<object>().ToList(), materialAcademico, userName, userNT);
                Auditoria.Auditar.AuditarList(materialAcademico.Autorias.Cast<object>().ToList(), _maPersistente.Autorias.Cast<object>().ToList(), materialAcademico, userName, userNT);
                Auditoria.Auditar.AuditarList(materialAcademico.MaterialRelacionado.Cast<object>().ToList(), _maPersistente.MaterialRelacionado.Cast<object>().ToList(), materialAcademico, userName, userNT);


            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// Actualiza un objeto <see cref="MaterialAcademico"/> en la base de datos.
        /// </summary>
        /// <param name="materialAcademico"></param>
        /// <param name="userName"></param>
        /// <param name="userNT"></param>
        public void Update(MaterialAcademico materialAcademico, string userName, string userNT)
        {
            bool _generarPDF = DocumentoComparer(materialAcademico.Documento, materialAcademico.DocumentoPersistente, materialAcademico.DocumentoPDF);
            bool _actulizarFechaPDF = (_generarPDF)?false:true;
            //Auditoria
            MaterialAcademico _maPersistente = Get(materialAcademico.Id);
            Auditoria.Auditar.AuditarObject(materialAcademico, _maPersistente,userName,userNT);
            Auditoria.Auditar.AuditarList(materialAcademico.AreasAcademicas.Cast<object>().ToList(), _maPersistente.AreasAcademicas.Cast<object>().ToList(), materialAcademico, userName, userNT);
            Auditoria.Auditar.AuditarList(materialAcademico.PalabrasClaves.Cast<object>().ToList(), _maPersistente.PalabrasClaves.Cast<object>().ToList(), materialAcademico, userName, userNT);
            Auditoria.Auditar.AuditarList(materialAcademico.GruposAcademicos.Cast<object>().ToList(), _maPersistente.GruposAcademicos.Cast<object>().ToList(), materialAcademico, userName, userNT);
            Auditoria.Auditar.AuditarList(materialAcademico.Autorias.Cast<object>().ToList(), _maPersistente.Autorias.Cast<object>().ToList(), materialAcademico, userName, userNT);
            Auditoria.Auditar.AuditarList(materialAcademico.MaterialRelacionado.Cast<object>().ToList(), _maPersistente.MaterialRelacionado.Cast<object>().ToList(), materialAcademico, userName, userNT);

            //si el material esta en estado publicado, actualiza el OPN
            if (_generarPDF && ((EnumEstadosDeProcesos.Estados)materialAcademico.IdEstado).Equals(EnumEstadosDeProcesos.Estados.Publicado))
                (new NotificacionesManager()).NotificarActualizacionOPN(materialAcademico.Id);

            int rowsAffected = this._materialAcademicoDataAccess.Update(materialAcademico,_actulizarFechaPDF);
            materialAcademico.Ts = Get(materialAcademico.Id).Ts;
            SaveAreaAcademica(materialAcademico);
            SavePalabraClave(materialAcademico);
            SaveGrupoAcademico(materialAcademico);
            SaveDelegado(materialAcademico);
            SaveAutoria(materialAcademico);
            SaveMaterialRelacion(materialAcademico);                      
            
        }                

        /// <summary>
        /// Elimina un objeto <see cref="MaterialAcademico"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="MaterialAcademico" /></param>
        public void Delete(int id)
        {
            int rowsAffected = this._materialAcademicoDataAccess.Delete(id);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }

        /// <summary>
        /// /// Agrego la autoria al material academico
        /// </summary>
        /// <param name="materialAcademico"></param>
        /// <param name="idMencion"></param>
        /// <param name="idPersona"></param>
        /// <param name="fecha"></param>
        /// <param name="observaciones"></param>
        public void NuevaAutoria(MaterialAcademico materialAcademico, object idMencion, object idPersona, object fecha, object observaciones, int idDear, string Dear)
        {
            var _rOrden = from A in materialAcademico.Autorias
                          orderby A.Orden descending
                          select A.Orden;

            int _orden = (_rOrden.Count() > 0) ? (int.Parse(_rOrden.ElementAt(0).ToString()) + 1) : 1;
            Persona _pEntity = (new PersonaManager()).Get(int.Parse(idPersona.ToString()));
            Mencion _mEntity = (new MencionManager()).Get(int.Parse(idMencion.ToString()));

            Autoria _new = new Autoria();
            _new.Id_Dear = idDear;
            _new.DescripcionEspanol = Dear;
            _new.Apellido = _pEntity.Apellidos;
            _new.ContratoFirmadoCheckPI = false;
            _new.ContratoFirmadoCheckProf = false;
            _new.Cuil = _pEntity.CUIL;
            _new.Fecha = DateTime.Parse(fecha.ToString());
            _new.Id = _pEntity.Id;
            _new.Documento = _pEntity.Documento;
            _new.IdMencion = _mEntity.Id;
            _new.IdPersona = _pEntity.Id;
            _new.IsDelete = false;
            _new.Mencion = _mEntity.Descripcion;
            _new.Nombre = _pEntity.PrimerNombre;
            _new.Observaciones = observaciones.ToString();
            _new.Orden = _orden;
            _new.Procedencia = _pEntity.Procedencia;
            _new.SegundoNombre = _pEntity.SegundoNombre;
            _new.TipoDocumento = (_pEntity.idTipoDocumento != null) ? (new TipoDocumentoManager()).Get((int)_pEntity.idTipoDocumento).Nombre : string.Empty;

            materialAcademico.Autorias.Add(_new);

        }

        /// <summary>
        /// Modifico el orden de la autoria
        /// Si el parametro incrementar es falso baja el orden 
        /// si el parametro incrementar es true sube el orden
        /// </summary>
        /// <param name="materialAcademico"></param>
        /// <param name="autoriaseleccionada"></param>
        /// <param name="incrementar"></param>
        public void ModificarOrden(MaterialAcademico materialAcademico, Autoria autoriaseleccionada, bool incrementar)
        { }

        /// <summary>
        /// Grabo las areas academicas del material academico
        /// </summary>
        /// <param name="materialAcademico"></param>
        void SaveAreaAcademica(MaterialAcademico materialAcademico)
        {
            (new MaterialAcademicoDataAccess()).SaveAreaAcademica(materialAcademico);
        }

        /// <summary>
        /// Grabo las palabras claves
        /// </summary>
        /// <param name="materialAcademico"></param>
        void SavePalabraClave(MaterialAcademico materialAcademico)
        {
            (new MaterialAcademicoDataAccess()).SavePalabraClave(materialAcademico);
        }

        /// <summary>
        /// Grabo los grupos academicos
        /// </summary>
        /// <param name="materialAcademico"></param>
        void SaveGrupoAcademico(MaterialAcademico materialAcademico)
        {
            (new MaterialAcademicoDataAccess()).SaveGrupoAcademico(materialAcademico);
        }

        /// <summary>
        /// Grabo la autoria
        /// </summary>
        /// <param name="materialAcademico"></param>
        void SaveAutoria(MaterialAcademico materialAcademico)
        {
            MaterialAcademico _myMaterial = this.Get(materialAcademico.Id);
            MaterialAcademicoMencionManager _mam = new MaterialAcademicoMencionManager();
            //Armo el delete
            var _rDelete = from _Au in _myMaterial.Autorias
                           where (from _A in materialAcademico.Autorias
                                  where _A.IdMaterialAcademico == _Au.IdMaterialAcademico
                                  && _A.IdPersona == _Au.IdPersona
                                  && _A.IdMencion == _Au.IdMencion
                                  select _A).Count() == 0
                           select _Au;

            foreach (Autoria _delAutoria in _rDelete)
                _mam.Delete(_delAutoria.IdMaterialAcademico, _delAutoria.IdPersona, _delAutoria.IdMencion);

            //Armo el insert
            var _rInsert = from _AI in materialAcademico.Autorias
                           where (from _A in _myMaterial.Autorias
                                  where _AI.IdMaterialAcademico == _A.IdMaterialAcademico
                                  && _AI.IdPersona == _A.IdPersona
                                  && _AI.IdMencion == _A.IdMencion
                                  select _A).Count() == 0
                           select _AI;

            foreach (Autoria _insAutoria in _rInsert)
            {
                MaterialAcademicoMencion _new = new MaterialAcademicoMencion();
                _new.ContratoFirmadoCheckPI = _insAutoria.ContratoFirmadoCheckPI;
                _new.ContratoFirmadoCheckProf = _insAutoria.ContratoFirmadoCheckProf;
                _new.Fecha = _insAutoria.Fecha;
                _new.IdMaterialAcademico = materialAcademico.Id;
                _new.IdMencion = _insAutoria.IdMencion;
                _new.IdPersona = _insAutoria.IdPersona;
                _new.Observaciones = _insAutoria.Observaciones;
                _new.Orden = _insAutoria.Orden;
                if (_insAutoria.Id_Dear > 0)
                    _new.Id_Dear = _insAutoria.Id_Dear;
                else
                    _new.Id_Dear = null;
                _mam.Insert(_new);
            }

            //Armo el update
            var _rUpdate = from Me in
                               (from _AI in materialAcademico.Autorias
                                select new
                                {
                                    mam = _mam.Get(_AI.IdMaterialAcademico, _AI.IdPersona, _AI.IdMencion),
                                    checkPRof = _AI.ContratoFirmadoCheckProf,
                                    checkPi = _AI.ContratoFirmadoCheckPI,
                                    ord = _AI.Orden
                                })
                           where Me.mam != null
                           select Me;

            for (int i = 0; i < _rUpdate.Count(); i++)
            {
                MaterialAcademicoMencion _obj = _rUpdate.ElementAt(i).mam;
                _obj.ContratoFirmadoCheckProf = _rUpdate.ElementAt(i).checkPRof.Value;
                _obj.ContratoFirmadoCheckPI = _rUpdate.ElementAt(i).checkPi.Value;
                _obj.Orden = _rUpdate.ElementAt(i).ord;

                _mam.Update(_obj);
            }





        }

        /// <summary>
        /// Grobo los delegados
        /// </summary>
        /// <param name="materialAcademico"></param>
        void SaveDelegado(MaterialAcademico materialAcademico)
        {
            (new MaterialAcademicoDataAccess()).SaveDelegado(materialAcademico);
        }

        /// <summary>
        /// Grabo el matarial relacionado
        /// </summary>
        /// <param name="materialAcademico"></param>
        void SaveMaterialRelacion(MaterialAcademico materialAcademico)
        {
            //Valido lo que se elimno
            string _mRelacion = string.Empty;
            foreach (MaterialRelacionado _mr in materialAcademico.MaterialRelacionado)
                _mRelacion += string.Format("{0}|", _mr.IdMAterialAcademicoRelacion.ToString());

            (new MaterialAcademicoRelacionadoDataAccess()).Save(materialAcademico.Id, _mRelacion);
        }

        /// <summary>
        /// Armo el codígo Material academico
        /// </summary>
        /// <param name="idOrigen"></param>
        /// <param name="idTipoMaterial"></param>
        /// <param name="idAreaAcademica"></param>
        /// <param name="idIdioma"></param>
        /// <param name="nroCorrelativo"></param>
        /// <returns></returns>
        public string GenerarCodigoMaterialAcademico(int idOrigen, int idTipoMaterial, List<int> idsAreasAcademica, int idIdioma, out int nroCorrelativo)
        {            
            nroCorrelativo = 0;
            int _origenLength = int.Parse(WebConfigEntity.GetValueByKay(KEYs.CODIGOIAE_ORIGEN));
            int _tipoMaterialLength = int.Parse(WebConfigEntity.GetValueByKay(KEYs.CODIGOIAE_TIPOMATERIAL));
            int _codAreaLength = int.Parse(WebConfigEntity.GetValueByKay(KEYs.CODIGOIAE_CODAREA));
            int _nroCorrelativoLength = int.Parse(WebConfigEntity.GetValueByKay(KEYs.CODIGOIAE_NROCORRELATIVO));
            int _idiomaLength = int.Parse(WebConfigEntity.GetValueByKay(KEYs.CODIGOIAE_IDIOMA));

            Origen _origenEntity = (new OrigenManejador()).Get(idOrigen);
            TipoMaterial _tipoMatearialEntity = (new TipoMaterialManager()).Get(idTipoMaterial);
            Idioma _idiomaEntity = (new IdiomaManager()).Get(idIdioma);

            string _origen = (_origenEntity != null) ? _origenEntity.DescripcionCorta : string.Empty;
            string _tipoMaterial = (_tipoMatearialEntity != null) ? _tipoMatearialEntity.DescripcionCorta : string.Empty;
            string _codigoArea = string.Empty;
            string _nroCorrelativo = nroCorrelativo.ToString().PadLeft(_nroCorrelativoLength, char.Parse("0"));
            string _idioma = (_idiomaEntity != null) ? _idiomaEntity.DescripcionCorta : string.Empty;

            if (_origen.Length > _origenLength)
                _origen = _origen.Substring(0, _origenLength);

            if (_tipoMaterial.Length > _tipoMaterialLength)
                _tipoMaterial = _tipoMaterial.Substring(0, _tipoMaterialLength);

            if (_codigoArea.Length > _codAreaLength)
                _codigoArea = _codigoArea.Substring(0, _codAreaLength);

            if (_idioma.Length > _idiomaLength)
                _idioma = _idioma.Substring(0, _idiomaLength);

            if (idsAreasAcademica.Count == 1)
                _codigoArea = (new AreaAcademicaManejador()).Get(idsAreasAcademica[0]).DescripcionCorta;
            else if (idsAreasAcademica.Count > 1)
                _codigoArea = WebConfigEntity.GetValueByKay(KEYs.CODIGOIAE_MULTIAREAACADEMICA);
            else
                _codigoArea = "--";

            if (nroCorrelativo == 0)
                _nroCorrelativo = (new MaterialAcademicoDataAccess()).NuevoNumeroMaterial();

            nroCorrelativo = int.Parse(_nroCorrelativo);

            return string.Format("{0}-{1}{2}-{3}-{4}", _origen, _tipoMaterial, _codigoArea, _nroCorrelativo, _idioma).ToUpper();
        }

        /// <summary>
        /// Retorno si el usuario logueado es owner del material
        /// </summary>
        /// <param name="materialAcademico"></param>
        /// <param name="usuarioNT"></param>
        /// <returns></returns>
        public bool IsOwner(MaterialAcademico materialAcademico, string usuarioNT)
        {
            try
            {
                Persona _p = (new PersonaManager()).GetByUsuarioNT(usuarioNT);

                if (materialAcademico.IdPersonaCreacion.Equals(_p.Id))
                    return true;

                if ((from P in materialAcademico.PersonasDelegado where P.Id.Equals(_p.Id) select P).Count() > 0)
                    return true;
            }
            catch (Exception ex)
            {
                Log.logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Lumini.BusinessLogic.Enumeraciones.Procesos.Consulta, Lumini.BusinessLogic.Enumeraciones.Modulos.BusquedaMaterialAcademico);
                return false;
            }


            return false;
        }

        /// <summary>
        /// Retorna el material duplicado
        /// </summary>
        /// <param name="idMaterialReferente"></param>
        /// <param name="incrementearVersionado"></param>
        /// <returns></returns>
        public MaterialAcademico DuplicarMaterial(int idMaterialReferente, bool incrementearVersionado, string usurio, string usuarioNT)
        {
            MaterialAcademico _new = Get(idMaterialReferente);
            
            _new.Id = 0;
            _new.Codigo = (incrementearVersionado) ? _new.Codigo : string.Empty;
            _new.NumeroMaterial = (incrementearVersionado) ? _new.NumeroMaterial : 0;
            _new.IdPersonaCreacion = (new PersonaManager()).GetByUsuarioNT(usuarioNT).Id;
            _new.Documento = null;
            _new.DocumentoPDF = null;
            _new.IdEstado = null;
            _new.FechaCreacion = DateTime.Now; 
            _new.AutorizacionEmpresaPI = false;
            _new.AutorizacionEmpresaProfesor = false; ;
            _new.AutorizacionUsoPI = false;
            _new.AutorizacionUsoProf = false;
            _new.ResguardoObra = false;
            _new.ResguardoTitulo = false;
            _new.AutorizacionEmpresaProfesor = false;
            _new.SincronismoOk = false;
            _new.IsVersionAnterior = false;
            _new.Activo = true;
            _new.Version = 1;

            foreach (Autoria _au in _new.Autorias)
            {
                _au.ContratoFirmadoCheckPI = false;
                _au.ContratoFirmadoCheckProf = false;
            }
                                                                         
            if (incrementearVersionado)
            {
                List<MaterialAcademico> _lVersiones = GetList();
                ValidarNuevaVersion(_lVersiones, idMaterialReferente);

                var _rNumVersion = from V in _lVersiones
                                   where V.NumeroMaterial == _new.NumeroMaterial
                                   orderby V.Version descending
                                   select new { NuevoNumeroVersion = (V.Version + 1) };

                if (_rNumVersion.Count() > 0)
                    _new.Version = _rNumVersion.ElementAt(0).NuevoNumeroVersion;
                else
                    _new.Version = (_new.Version + 1);
            }

            return _new;
        }

        /// <summary>
        /// Valido si se debe permitir generar una una version
        /// </summary>
        /// <param name="listVersiones"></param>
        /// <param name="idMaterialReferente"></param>
        public void ValidarNuevaVersion(List<MaterialAcademico> listVersiones, int idMaterialReferente)
        {
            int _NumerMaterial = Get(idMaterialReferente).NumeroMaterial;

            var _result = from V in listVersiones
                          where ( V.NumeroMaterial == _NumerMaterial && V.Id != idMaterialReferente)
                          && V.Activo
                          && ((EnumEstadosDeProcesos.Estados)V.IdEstado) != EnumEstadosDeProcesos.Estados.Publicado
                          && ((EnumEstadosDeProcesos.Estados)V.IdEstado) != EnumEstadosDeProcesos.Estados.Publicado_Interior
                          select V;

            if (_result.Count() > 0)
                throw new Exception("No pueden existir versiones activas para el mismo número de material.");
        }

        /// <summary>
        /// Valida si el documento actual es igual al persistente
        /// </summary>
        /// <param name="documento"></param>
        /// <param name="documentoPersistente"></param>
        /// <returns></returns>
        public bool DocumentoComparer(object documento, object documentoPersistente, object documentoPDF)
        {
            bool result = false;
            if (documentoPDF == null)
                return true;

            if (documento == null)
                return true;

            if (documentoPersistente == null)
                return true;

            //Obtengo el contenido del documento
            byte[] bits = new byte[((byte[])documento).Length];
            bits = ((byte[])documento);

            //Obtengo el contenido del documentoPersistente
            byte[] bitsP = new byte[((byte[])documentoPersistente).Length];
            bitsP = ((byte[])documentoPersistente);               

            if (bits.Length == bitsP.Length)
            {
                int i = 0;

                while (i < bitsP.Length && (bitsP[i] == bits[i]))
                    i += 1;

                if (i == bitsP.Length)
                    result = true;
            }

            return result;
        }

        /// <summary>
        /// Valido si se permite editar el material
        /// </summary>
        /// <param name="materialAcademico"></param>
        /// <returns></returns>                                                                                        
        public bool PermitirEditar(MaterialAcademico materialAcademico)
        {
            Enumeraciones.EnumEstadosDeProcesos.Estados _Estado = ((Enumeraciones.EnumEstadosDeProcesos.Estados)materialAcademico.IdEstado.Value);

            switch (_Estado)
            {
                case Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Sin_Estado:
                case Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Borrador:
                case Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Verificar:
                case Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Publicado_Interior:
                case Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Registrar:
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Valido si se permite Enviar a verificar el material
        /// Solo se permite que envien a Verificar los materiales con 
        /// origen IAE y que esten en estado Borrador o Revisar
        /// </summary>
        /// <returns></returns>
        public bool PermitirEnviarAVerificar(MaterialAcademico materialAcademico)
        {
            if (!(new OrigenManejador()).IsOrigenIAE(materialAcademico.IdOrigen))
                return false;

            Enumeraciones.EnumEstadosDeProcesos.Estados _Estado = ((Enumeraciones.EnumEstadosDeProcesos.Estados)materialAcademico.IdEstado.Value);

            switch (_Estado)
            {
                case Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Borrador:
                case Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Revisar:

                    return true;
            }

            return false;
        }

        /// <summary>
        /// Valido si se permite enviar a Revisar el Material
        /// Solo se permite enviar a Revisar los materiales
        /// con origen IAE y estado Verificar
        /// </summary>
        /// <param name="materialAcademico"></param>
        /// <returns></returns>
        public bool PermitirEnviarARevisar(MaterialAcademico materialAcademico)
        {
            if (!(new OrigenManejador()).IsOrigenIAE(materialAcademico.IdOrigen))
                return false;

            Enumeraciones.EnumEstadosDeProcesos.Estados _Estado = ((Enumeraciones.EnumEstadosDeProcesos.Estados)materialAcademico.IdEstado.Value);

            switch (_Estado)
            {
                case Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Verificar:
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Valido si se permite enviar a Registrar el Material
        /// Solo se permite enviar a Registrar los materiales con 
        /// origen IAE y con estado Verificar o Publicado_Interior
        /// </summary>
        /// <param name="materialAcademico"></param>
        /// <returns></returns>
        public bool PermitirEnviarARegistrar(MaterialAcademico materialAcademico)
        {
            if (!(new OrigenManejador()).IsOrigenIAE(materialAcademico.IdOrigen))
                return false;

            if ((new TipoMaterialManager()).CedeDerechos(materialAcademico.IdTipoMaterial).Equals(EmunAmbitosTipoMaterial.No))
                return false;

            Enumeraciones.EnumEstadosDeProcesos.Estados _Estado = ((Enumeraciones.EnumEstadosDeProcesos.Estados)materialAcademico.IdEstado.Value);

            switch (_Estado)
            {
                case Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Verificar:
                case Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Publicado_Interior:
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Valido si se permite enviar a publicacion Interna el material
        /// Solo se permite envias a publicado_interior los materiales con 
        /// origen IAE y estado Verificar, o los origen no IAE con estado Borrador y no tiene que tener convinio
        /// </summary>
        /// <param name="materialAcademico"></param>
        /// <returns></returns>
        public bool PermitirEviarAPublicadoInteriror(MaterialAcademico materialAcademico)
        {
            Enumeraciones.EnumEstadosDeProcesos.Estados _Estado = ((Enumeraciones.EnumEstadosDeProcesos.Estados)materialAcademico.IdEstado.Value);

            if ((new OrigenManejador()).IsOrigenIAE(materialAcademico.IdOrigen))
            {
                switch (_Estado) //Si es origen IAE
                {
                    case Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Verificar:
                        return true;
                }
            }
            else
            {
                //Si es origen NO IAE
                if (materialAcademico.TieneConvenio.Value)
                    return false;

                switch (_Estado)
                {
                    case Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Borrador:
                        return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Valido si se permite enviar a publicar el material
        /// Solo se permite envias a publicado_interior los materiales con 
        /// origen IAE y estado Registrar, o los origen no IAE con estado Borrador
        /// y tiene que tener convenio de comercialización
        /// </summary>
        /// <param name="materialAcademico"></param>
        /// <returns></returns>
        public bool PermitirEnviarAPublicar(MaterialAcademico materialAcademico)
        {
            Enumeraciones.EnumEstadosDeProcesos.Estados _Estado = ((Enumeraciones.EnumEstadosDeProcesos.Estados)materialAcademico.IdEstado.Value);

            if ((new OrigenManejador()).IsOrigenIAE(materialAcademico.IdOrigen))
            {
                switch (_Estado) //Si es origen IAE
                {
                    case Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Registrar:
                        return true;

                    case EnumEstadosDeProcesos.Estados.Verificar:
                    case EnumEstadosDeProcesos.Estados.Publicado_Interior:
                        if ((new TipoMaterialManager()).CedeDerechos(materialAcademico.IdTipoMaterial).Equals(EmunAmbitosTipoMaterial.Si))
                            return false;

                        return true;                    
                }
            }
            else
            {
                //Si es origen NO IAE
                if (!materialAcademico.TieneConvenio.Value)
                    return false;

                switch (_Estado)//Si es origen NO IAE
                {
                    case Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Borrador:
                    case Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Publicado_Interior:
                        return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Valida si el documento es de tipo MSWord
        /// </summary>
        /// <param name="materialAcademico"></param>
        /// <returns></returns>
        public bool IsDocumentoWord(MaterialAcademico materialAcademico)        
        {
            if (materialAcademico.DocumentoExtension == null)
                return false;

            if (materialAcademico.DocumentoExtension.Equals(string.Empty))
                return false;

            if (materialAcademico.DocumentoExtension.Contains("word"))
                return true;

            return false;
        }

        /// <summary>
        /// Valido si el documento es de tipo PDF
        /// </summary>
        /// <param name="materialAcademico"></param>
        /// <returns></returns>
        public bool IsDocumentoPdf(MaterialAcademico materialAcademico)
        {
            if (materialAcademico.DocumentoExtension.Equals(string.Empty))
                return false;

            if (materialAcademico.DocumentoExtension.Contains("pdf"))
                return true;

            return false;
        }

        /// <summary>
        /// Retorno si el material es de tipo teaching note
        /// </summary>
        /// <param name="materialAcademico"></param>
        /// <returns></returns>
        public bool is_TeachingNote(MaterialAcademico materialAcademico)
        {
            if (materialAcademico.Id == 0)
                return false;

            if (materialAcademico.IdTipoMaterial.ToString().Equals(WebConfigEntity.GetValueByKay(KEYs.TEACHING_NOTE_TIPO_MATERIAL_ID)))
                return true;

            return false;
        }

        /// <summary>
        /// Retorna la busqueda de la pantalla busqueda de material
        /// </summary>
        /// <param name="idMencionAutor"></param>
        /// <param name="buscar"></param>
        /// <param name="idEstado"></param>
        /// <param name="actividad"></param>
        /// <param name="contratoCesion"></param>
        /// <param name="resguardoTitulo"></param>
        /// <param name="resguardoObra"></param>
        /// <param name="idAreaAcademica"></param>
        /// <param name="idTipoMaterial"></param>
        /// <param name="idOrigen"></param>
        /// <param name="idIdioma"></param>
        /// <param name="idIndustria"></param>
        /// <param name="idPersonaAutor"></param>
        /// <param name="buscarSoloTitulo"></param>
        /// <returns></returns>
        public DataSet GetBuscarMaterial(int idMencionAutor,
                                        string buscar,
                                        int? idEstado,
                                        int actividad,
                                        int contratoCesion,
                                        int resguardoTitulo,
                                        int resguardoObra,
                                        int idAreaAcademica,
                                        int idTipoMaterial,
                                        int idOrigen,
                                        int idIdioma,
                                        int idIndustria,
                                        int idPersonaAutor,
                                        bool buscarSoloTitulo,
                                        bool visualizaEstadoNoFinales,
                                        int idPersonaLogon )
        {
            return (new MaterialAcademicoDataAccess()).GetBuscarMaterial(idMencionAutor,
                                                                            buscar,
                                                                            idEstado,
                                                                            actividad,
                                                                            contratoCesion,
                                                                            resguardoTitulo,
                                                                            resguardoObra,
                                                                            idAreaAcademica,
                                                                            idTipoMaterial,
                                                                            idOrigen,
                                                                            idIdioma,
                                                                            idIndustria,
                                                                            idPersonaAutor,
                                                                            buscarSoloTitulo, 
                                                                            false,
                                                                            false,
                                                                            int.Parse(WebConfigEntity.GetValueByKay(KEYs.TEACHING_NOTE_TIPO_MATERIAL_ID)),false,false,
                                                                            visualizaEstadoNoFinales,idPersonaLogon,false);

           
        }


        /// <summary>
        /// /// Controla la busqueda para SharePoint
        /// Table[0] Resultado de la busqueda
        /// Table[1] Listado de Areas Academicas
        /// Table[2] Listado Tipo Material
        /// Table[3] Listado Origen
        /// Table[4] Listado Idioma
        /// Table[5] Listado Industria Sector
        /// Table[6] Listado Autores
        /// </summary>
        /// <param name="idMencionAutor"></param>
        /// <param name="buscar"></param>
        /// <param name="actividad"></param>
        /// <param name="contratoCesion"></param>
        /// <param name="resguardoTitulo"></param>
        /// <param name="resguardoObra"></param>
        /// <param name="idAreaAcademica"></param>
        /// <param name="idTipoMaterial"></param>
        /// <param name="idOrigen"></param>
        /// <param name="idIdioma"></param>
        /// <param name="idIndustria"></param>
        /// <param name="idPersonaAutor"></param>
        /// <param name="buscarSoloTitulo"></param>
        /// <param name="DescripcionesEnIngles"></param>
        /// <param name="solo_Teaching_Note"></param>
        /// <returns></returns>
        public DataSet GetBuscarSharePoint(int idMencionAutor,
                                       string buscar,
                                       int actividad,
                                       int contratoCesion,
                                       int resguardoTitulo,
                                       int resguardoObra,
                                       int idAreaAcademica,
                                       int idTipoMaterial,
                                       int idOrigen,
                                       int idIdioma,
                                       int idIndustria,
                                       int idPersonaAutor,
                                       bool buscarSoloTitulo,
                                       bool DescripcionesEnIngles,                           
                                       bool solo_Teaching_Note)
        {

            DataSet _ds = (new MaterialAcademicoDataAccess()).GetBuscarMaterial(idMencionAutor,
                                                                            buscar,
                                                                            (int)EnumEstadosDeProcesos.Estados.Publicado,
                                                                            1,
                                                                            contratoCesion,
                                                                            resguardoTitulo,
                                                                            resguardoObra,
                                                                            idAreaAcademica,
                                                                            idTipoMaterial,
                                                                            idOrigen,
                                                                            idIdioma,
                                                                            idIndustria,
                                                                            idPersonaAutor,
                                                                            buscarSoloTitulo, 
                                                                            DescripcionesEnIngles, 
                                                                            solo_Teaching_Note,
                                                                            int.Parse(WebConfigEntity.GetValueByKay(KEYs.TEACHING_NOTE_TIPO_MATERIAL_ID)),false,false,false,0,true );

            //Retorno solo los tipos de material no teachingNote para la busqueda lateral de sharePoint
            DataTable _dt = _ds.Tables[2];

            DataRow[] _dr = _dt.Select("Id <>" + WebConfigEntity.GetValueByKay(KEYs.TEACHING_NOTE_TIPO_MATERIAL_ID));

            DataTable _newDt = _ds.Tables[2].Clone();
            foreach (DataRow row in _dr)
            {
                DataRow _newRow = _newDt.NewRow();
                _newRow[0] = row[0];
                _newRow[1] = row[1];

                _newDt.Rows.Add(_newRow);
            }
            _ds.Tables[2].Rows.Clear();
            foreach (DataRow r in _newDt.Rows)
            {
                DataRow _newR = _ds.Tables[2].NewRow();
                _newR[0] = r[0];
                _newR[1] = r[1];
                _ds.Tables[2].Rows.Add(_newR);
            }
     
            return _ds;
        }

        /// <summary>
        /// Retorna los materiales academicos destacados 
        /// para el portal de SharePoint
        /// </summary>
        /// <param name="idMencionAutor"></param>
        /// <param name="buscar"></param>
        /// <param name="actividad"></param>
        /// <param name="contratoCesion"></param>
        /// <param name="resguardoTitulo"></param>
        /// <param name="resguardoObra"></param>
        /// <param name="idAreaAcademica"></param>
        /// <param name="idTipoMaterial"></param>
        /// <param name="idOrigen"></param>
        /// <param name="idIdioma"></param>
        /// <param name="idIndustria"></param>
        /// <param name="idPersonaAutor"></param>
        /// <param name="buscarSoloTitulo"></param>
        /// <param name="DescripcionesEnIngles"></param>
        /// <param name="solo_Teaching_Note"></param>
        /// <returns></returns>
        public DataTable GetMaterialesDestacadoSharePoint(int idMencionAutor,
                                       string buscar,
                                       int actividad,
                                       int contratoCesion,
                                       int resguardoTitulo,
                                       int resguardoObra,
                                       int idAreaAcademica,
                                       int idTipoMaterial,
                                       int idOrigen,
                                       int idIdioma,
                                       int idIndustria,
                                       int idPersonaAutor,
                                       bool buscarSoloTitulo,
                                       bool DescripcionesEnIngles,
                                       bool solo_Teaching_Note)
        {

            return (new MaterialAcademicoDataAccess()).GetBuscarMaterial(idMencionAutor,
                                                                            buscar,
                                                                            (int)EnumEstadosDeProcesos.Estados.Publicado,
                                                                            1,
                                                                            contratoCesion,
                                                                            resguardoTitulo,
                                                                            resguardoObra,
                                                                            idAreaAcademica,
                                                                            idTipoMaterial,
                                                                            idOrigen,
                                                                            idIdioma,
                                                                            idIndustria,
                                                                            idPersonaAutor,
                                                                            buscarSoloTitulo,
                                                                            DescripcionesEnIngles,
                                                                            solo_Teaching_Note,
                                                                            int.Parse(WebConfigEntity.GetValueByKay(KEYs.TEACHING_NOTE_TIPO_MATERIAL_ID)), true, false,false,0,true).Tables[0];
        }

        /// <summary>
        /// Retorna los materiales academicos Novedad
        /// para el portal de SharePoint
        /// </summary>
        /// <param name="idMencionAutor"></param>
        /// <param name="buscar"></param>
        /// <param name="actividad"></param>
        /// <param name="contratoCesion"></param>
        /// <param name="resguardoTitulo"></param>
        /// <param name="resguardoObra"></param>
        /// <param name="idAreaAcademica"></param>
        /// <param name="idTipoMaterial"></param>
        /// <param name="idOrigen"></param>
        /// <param name="idIdioma"></param>
        /// <param name="idIndustria"></param>
        /// <param name="idPersonaAutor"></param>
        /// <param name="buscarSoloTitulo"></param>
        /// <param name="DescripcionesEnIngles"></param>
        /// <param name="solo_Teaching_Note"></param>
        /// <returns></returns>
        public DataTable GetMaterialesNovedadSharePoint(int idMencionAutor,
                                       string buscar,
                                       int actividad,
                                       int contratoCesion,
                                       int resguardoTitulo,
                                       int resguardoObra,
                                       int idAreaAcademica,
                                       int idTipoMaterial,
                                       int idOrigen,
                                       int idIdioma,
                                       int idIndustria,
                                       int idPersonaAutor,
                                       bool buscarSoloTitulo,
                                       bool DescripcionesEnIngles,
                                       bool solo_Teaching_Note)
        {

            return (new MaterialAcademicoDataAccess()).GetBuscarMaterial(idMencionAutor,
                                                                            buscar,
                                                                            (int)EnumEstadosDeProcesos.Estados.Publicado,
                                                                            1,
                                                                            contratoCesion,
                                                                            resguardoTitulo,
                                                                            resguardoObra,
                                                                            idAreaAcademica,
                                                                            idTipoMaterial,
                                                                            idOrigen,
                                                                            idIdioma,
                                                                            idIndustria,
                                                                            idPersonaAutor,
                                                                            buscarSoloTitulo,
                                                                            DescripcionesEnIngles,
                                                                            solo_Teaching_Note,
                                                                            int.Parse(WebConfigEntity.GetValueByKay(KEYs.TEACHING_NOTE_TIPO_MATERIAL_ID)), false, true,false,0,true).Tables[7];           

        }

        /// <summary>
        /// Retorno los materiales realacionado para el id principal
        /// </summary>
        /// <param name="isIngles"></param>
        /// <param name="idMaterialPadre"></param>
        /// <returns></returns>
        public DataSet GetMaterialesRelacionadosSharePoint(bool isIngles, int idMaterialPadre)
        {
            int idTeachingNote = int.Parse(WebConfigEntity.GetValueByKay(KEYs.TEACHING_NOTE_TIPO_MATERIAL_ID).ToString()); ;
            int idMencionAutor=int.Parse(WebConfigEntity.GetValueByKay(KEYs.ID_MENCION_AUTOR).ToString());
            int idEstado = (int) EnumEstadosDeProcesos.Estados.Publicado;
            
            return (new MaterialAcademicoDataAccess()).GetMaterialesRelacionadosSharePoint(idTeachingNote, isIngles, idMencionAutor, idMaterialPadre, idEstado, true);
        }

    }
}