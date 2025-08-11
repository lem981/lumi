using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.BusinessLogic.Log;
using Lumini.DataAccess;
using Lumini.BPM.BPM_Services;
using Lumini.DataAccess.PAC_Ws;

namespace Lumini.BPM
{
    public class Manager
    {

        /// <summary>
        /// Reliza la carga inicial al BPM
        /// </summary>
        /// <param name="materialacademico"></param>
        /// <param name="userName"></param>
        public static void CargaInicial(int idMaterial, string DescripcionTM, bool isIAE, int idTipoMaterial, string userName)
        {
            string _folderId = string.Empty;
            try
            {
                GestionMaterialAcademicoService _srv = BPM_Connection(userName);

                _folderId = _srv.BlankFormsCargaInicial(idMaterial, DescripcionTM, isIAE, idTipoMaterial);

                if (BPM.Manager.GetFolderByTrace(idMaterial).Equals(string.Empty))
                {
                    if (!_folderId.Equals(string.Empty))
                        GrabarTrace(_folderId, idMaterial);
                }
            }
            catch (Exception e)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", e.Message, e.StackTrace), Procesos.BPM_CambioEstado, Modulos.WebServices_BPM);
                if (e.Source.Equals("LuminiBPM"))
                    throw e;
            }
            finally { }

        }


        /// <summary>
        /// Seteo el estado del matarial academico como Borrador
        /// </summary>
        /// <param name="idMaterialAcademico"></param>
        /// <param name="userName"></param>
        public static void Borrador(object materialacademico, object userName)
        {
            MaterialAcademico _Entity = (MaterialAcademico)materialacademico;
            TipoMaterial _TM_Ent = (new TipoMaterialManager()).Get(_Entity.IdTipoMaterial);
            bool _isIAE = (new OrigenManejador()).IsOrigenIAE(_Entity.IdOrigen);
            string _folderId = string.Empty;

            if (WebConfigEntity.GetValueByKay(KEYs.ACTIVAR_BPM).Equals("0"))
            {
                (new CambiarEstadoDataAccess()).CambiarEstado(_Entity.Id, EnumEstadosDeProcesos.Estados.Borrador);
            }
            else
            {
                try
                {
                    GestionMaterialAcademicoService _srv = BPM_Connection(userName);

                    _folderId = _srv.BlankFormsau_CrearMaterial(_Entity.Id, _TM_Ent.Descripcion, _isIAE, _Entity.IdTipoMaterial);

                    if (BPM.Manager.GetFolderByTrace(_Entity.Id).Equals(string.Empty))
                    {
                        if (!_folderId.Equals(string.Empty))
                            GrabarTrace(_folderId, _Entity.Id);
                    }
                }
                catch (Exception e)
                {
                    logManager.LogError(string.Format("{0} <br/> {1}", e.Message, e.StackTrace), Procesos.BPM_CambioEstado, Modulos.WebServices_BPM);
                    if (e.Source.Equals("LuminiBPM"))
                        throw e;
                }
                finally { }
            }
        }

        /// <summary>
        /// Seteo el estado del matarial academico como a Verificar
        /// </summary>
        /// <param name="idMaterialAcademico"></param>
        /// <param name="userName"></param>
        /// <param name="origen"></param>
        /// <param name="activo"></param>
        /// <param name="comercializacion"></param>
        public static void Verificar(object materialAcademico, object userName)
        {
            try
            {
                MaterialAcademico _Entity = (MaterialAcademico)materialAcademico;

                //Aplico las reglas de de negocio
                if (!(new OrigenManejador()).IsOrigenIAE(_Entity.IdOrigen) || !_Entity.Activo)
                {
                    Exception _newEx = new Exception("El Material no cumple con los requisitos para enviarse a verificar <br> El mismo debe ser origen iae, estar activo y Autorizado por Prof");
                    _newEx.Source = "LuminiBPM";
                    throw _newEx;
                }


                //Valido la firma de contrato
                switch ((new TipoMaterialManager()).CedeDerechos(_Entity.IdTipoMaterial))
                {
                    case EmunAmbitosTipoMaterial.Si:
                        var _result = from A in _Entity.Autorias
                                      join M in (new MencionManager()).GetList() on A.IdMencion equals M.Id
                                      where (M.FirmaContrato) && (!A.ContratoFirmadoCheckProf.Value)
                                      select M;

                        if (_result.Count() > 0)
                        {
                            Exception _newEx = new Exception("Se requiere la fima de contrato del profesor");
                            _newEx.Source = "LuminiBPM";
                            throw _newEx;
                        }

                        break;
                }

                ValidarDocumento(_Entity);


                //Empieza el proceso de cambio de estado
                if (WebConfigEntity.GetValueByKay(KEYs.ACTIVAR_BPM).Equals("0"))
                {
                    (new CambiarEstadoDataAccess()).CambiarEstado(_Entity.Id, EnumEstadosDeProcesos.Estados.Verificar);
                }
                else
                {
                    string _folderId = GetFolderByTrace(_Entity.Id);

                    GestionMaterialAcademicoService _srv = BPM_Connection(userName);

                    switch (((EnumEstadosDeProcesos.Estados)_Entity.IdEstado))
                    {
                        case EnumEstadosDeProcesos.Estados.Borrador:
                            _folderId = _srv.Borradorau_aVerificar(_folderId, _Entity.TieneConvenio.Value);
                            break;
                        case EnumEstadosDeProcesos.Estados.Revisar:
                            _folderId = _srv.EsperandoRevisionau_aVerificarMaterialCorregido(_folderId);
                            break;
                    }
                }
            }
            catch (Exception e)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", e.Message, e.StackTrace), Procesos.BPM_CambioEstado, Modulos.WebServices_BPM);
                if (e.Source.Equals("LuminiBPM"))
                    throw e;
            }
            finally { }

        }

        /// <summary>
        /// Seteo el estado del matarial academico como a Revisar
        /// </summary>
        /// <param name="idMaterialAcademico"></param>
        /// <param name="userName"></param>
        public static void Revisar(object materialAcademico, object userName)
        {
            try
            {
                MaterialAcademico _entity = (MaterialAcademico)materialAcademico;

                //Aplico las reglas de negocion
                if (!(new OrigenManejador()).IsOrigenIAE(_entity.IdOrigen) || !_entity.Activo)
                {
                    Exception _newEx = new Exception("El Material no cumple con los requisitos para enviarse a Revisar <br> El mismo debe ser origen iae, estar activo");
                    _newEx.Source = "LuminiBPM";
                    throw _newEx;
                }

                //Empieza el proceso de cambio de estado
                if (WebConfigEntity.GetValueByKay(KEYs.ACTIVAR_BPM).Equals("0"))
                {
                    (new CambiarEstadoDataAccess()).CambiarEstado(_entity.Id, EnumEstadosDeProcesos.Estados.Revisar);
                }
                else
                {
                    GestionMaterialAcademicoService _srv = BPM_Connection(userName);
                    TipoMaterial _TM_Ent = (new TipoMaterialManager()).Get(_entity.IdTipoMaterial);
                    bool _isOrigenIAE = (new OrigenManejador()).IsOrigenIAE(_entity.IdOrigen);
                    string _nombreMaterial = _TM_Ent.Descripcion;

                    string _folderId = GetFolderByTrace(_entity.Id);
                    _srv.EsperandoVerificacionau_VerificarMaterialCorregido(_folderId);

                }
            }
            catch (Exception e)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", e.Message, e.StackTrace), Procesos.BPM_CambioEstado, Modulos.WebServices_BPM);
                if (e.Source.Equals("LuminiBPM"))
                    throw e;
            }
            finally { }
        }

        /// <summary>
        /// Seteo el estado del matarial academico como a Registrar
        /// </summary>
        /// <param name="idMaterialAcademico"></param>
        /// <param name="userName"></param>
        /// <param name="origen"></param>
        /// <param name="activo"></param>
        /// <param name="comercializacion"></param>
        /// <param name="registracion"></param>
        public static void Registrar(object materialAcademico, object userName)
        {
            try
            {
                MaterialAcademico _Entity = (MaterialAcademico)materialAcademico;
                TipoMaterial _TM_Ent = (new TipoMaterialManager()).Get(_Entity.IdTipoMaterial);
                EnumEstadosDeProcesos.Estados _Estado = ((EnumEstadosDeProcesos.Estados)_Entity.IdEstado);
                bool _requiereRegistracion = (!(new TipoMaterialManager()).CedeDerechos(_TM_Ent.Id).Equals(EmunAmbitosTipoMaterial.No));

                //Aplico las reglas de negocio
                if (!(new OrigenManejador()).IsOrigenIAE(_Entity.IdOrigen) || !_Entity.Activo || _Entity.MaterialProvisorio)
                {
                    Exception _newEx = new Exception("El Material no cumple con los requisitos para enviarse a Registrar <br> El mismo debe ser origen iae, estar activo y no ser material provisorio");
                    _newEx.Source = "LuminiBPM";
                    throw _newEx;
                }

                if (_TM_Ent.CedeDerechos == 2)
                {
                    Exception _newEx = new Exception("El Material no requiere registración");
                    _newEx.Source = "LuminiBPM";
                    throw _newEx;
                }

                ControlarVersionesPorCambioDeEstado(EnumEstadosDeProcesos.Estados.Registrar, _Entity, userName);

                var _valCHKContrato = from A in _Entity.Autorias
                                      where A.ContratoFirmadoCheckProf.Value
                                      select A;

                if (_valCHKContrato.Count() == 0)
                {
                    Exception _newEx = new Exception("El Material requiere la firma de contrato de cesión");
                    _newEx.Source = "LuminiBPM";
                    throw _newEx;
                }

                //Empieza el proceso de cambio de estado
                if (WebConfigEntity.GetValueByKay(KEYs.ACTIVAR_BPM).Equals("0"))
                {
                    (new CambiarEstadoDataAccess()).CambiarEstado(_Entity.Id, EnumEstadosDeProcesos.Estados.Registrar);
                }
                else
                {
                    bool _isOrigenIAE = (new OrigenManejador()).IsOrigenIAE(_Entity.IdOrigen);
                    string _nombreMaterial = _TM_Ent.Descripcion;

                    string _folderId = GetFolderByTrace(_Entity.Id);
                    GestionMaterialAcademicoService _srv = BPM_Connection(userName);

                    switch (_Estado)
                    {
                        case EnumEstadosDeProcesos.Estados.Verificar:
                            _srv.EsperandoVerificacionau_AprobarMaterial(_folderId, _Entity.MaterialProvisorio, (_TM_Ent.ISBN.Value == 1) ? true : false, string.Empty);
                            break;

                        case EnumEstadosDeProcesos.Estados.Publicado_Interior:
                            _srv.PublicadoInteriorau_Publicar(_folderId, _requiereRegistracion);
                            break;
                    }
                }
            }
            catch (Exception e)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", e.Message, e.StackTrace), Procesos.BPM_CambioEstado, Modulos.WebServices_BPM);
                if (e.Source.Equals("LuminiBPM"))
                    throw e;
            }
            finally { }

        }

        /// <summary>
        /// Seteo el estado del matarial academico como Publicado
        /// </summary>
        /// <param name="idMaterialAcademico"></param>
        /// <param name="userName"></param>
        /// <param name="origen"></param>
        /// <param name="activo"></param>
        /// <param name="comercializacion"></param>
        /// <param name="registracion"></param>
        public static void Publicar(object materialAcademico, object userName)
        {
            try
            {
                MaterialAcademico _entity = ((MaterialAcademico)materialAcademico);
                TipoMaterial _Tm = (new TipoMaterialManager()).Get(_entity.IdTipoMaterial);

                if (!(new OrigenManejador()).IsOrigenIAE(_entity.IdOrigen))
                {
                    if (_entity.TieneConvenio == null)
                        _entity.TieneConvenio = false;

                    if (_entity.TieneConvenio.Value)
                        ValidarDocumento(_entity);

                    if (!_entity.Activo || !_entity.TieneConvenio.Value)
                    {
                        Exception _newEx = new Exception("El Material no cumple con los requisitos para enviarse a Publicar.");
                        _newEx.Source = "LuminiBPM";
                        throw _newEx;
                    }
                }
                else
                {
                    ValidarDocumento(_entity);


                    if (!_entity.Activo)
                    {
                        Exception _newEx = new Exception("El Material debe estar activo.");
                        _newEx.Source = "LuminiBPM";
                        throw _newEx;
                    }

                    if (_Tm.CedeDerechos == 1)
                    {

                        if (_entity.AutorizacionEmpresaPI != null && _entity.AutorizacionEmpresaPI.Value == false)
                        {
                            Exception _newEx = new Exception("El Material requiere autorización de empresa.");
                            _newEx.Source = "LuminiBPM";
                            throw _newEx;
                        }

                        /*
                        if (_entity.ResguardoObra != null)
                            if (!_entity.ResguardoObra.Value)
                            {
                                Exception _newEx = new Exception("El Material requiere resguardo de obra.");
                                _newEx.Source = "Cambio de estado a Publicar, Requisitos no cumplidos";
                                throw _newEx;                                                                      
                            }
                          */

                        if (_entity.ResguardoTitulo != null)
                            if (!_entity.ResguardoTitulo.Value)
                            {
                                Exception _newEx = new Exception("El Material requiere resguardo de título.");
                                _newEx.Source = "LuminiBPM";
                                throw _newEx;
                            }
                    }

                    if (_Tm.ISBN.Value == 1)
                    {
                        if (_entity.ISBN.Equals(string.Empty))
                        {
                            Exception _newEx = new Exception("El Material requiere ISBN.");
                            _newEx.Source = "LuminiBPM";
                            throw _newEx;
                        }
                    }


                    //Valido la firma de contrato
                    switch ((new TipoMaterialManager()).CedeDerechos(_Tm.Id))
                    {
                        case EmunAmbitosTipoMaterial.Si:
                            var _result = from A in _entity.Autorias
                                          join M in (new MencionManager()).GetList() on A.IdMencion equals M.Id
                                          where (M.FirmaContrato) && (!A.ContratoFirmadoCheckPI.Value)
                                          select M;

                            if (_result.Count() > 0)
                            {
                                Exception _newEx = new Exception("Se requiere la fima de contrato del profesor");
                                _newEx.Source = "LuminiBPM";
                                throw _newEx;
                            }

                            break;
                    }
                }

                ControlarVersionesPorCambioDeEstado(EnumEstadosDeProcesos.Estados.Publicado, _entity, userName);

                //Empieza el proceso de cambio de estado
                if (WebConfigEntity.GetValueByKay(KEYs.ACTIVAR_BPM).Equals("0"))
                {
                    (new CambiarEstadoDataAccess()).CambiarEstado(_entity.Id, EnumEstadosDeProcesos.Estados.Publicado);
                }
                else
                {
                    GestionMaterialAcademicoService _srv = BPM_Connection(userName);
                    TipoMaterial _TM_Ent = (new TipoMaterialManager()).Get(_entity.IdTipoMaterial);
                    bool _isOrigenIAE = (new OrigenManejador()).IsOrigenIAE(_entity.IdOrigen);
                    string _nombreMaterial = _TM_Ent.Descripcion;
                    bool _requiereRegistracion = (!(new TipoMaterialManager()).CedeDerechos(_Tm.Id).Equals(EmunAmbitosTipoMaterial.No));
                    EnumEstadosDeProcesos.Estados _estado = ((EnumEstadosDeProcesos.Estados)_entity.IdEstado);

                    string _folderId = GetFolderByTrace(_entity.Id);

                    switch (_estado)
                    {
                        case EnumEstadosDeProcesos.Estados.Publicado_Interior:
                            _srv.PublicadoInteriorau_Publicar(_folderId, _requiereRegistracion);
                            break;

                        case EnumEstadosDeProcesos.Estados.Registrar:
                            _srv.EsperandoRegistracionau_Registrar(_folderId);
                            break;

                        case EnumEstadosDeProcesos.Estados.Verificar:
                            _srv.EsperandoVerificacionau_AprobarMaterial(_folderId, _entity.MaterialProvisorio, (_TM_Ent.ISBN.Value == 1) ? true : false, EnumEstadosDeProcesos.AmbitoPublicacion.Publicado.ToString());
                            break;
                    }


                }
            }
            catch (Exception e)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", e.Message, e.StackTrace), Procesos.BPM_CambioEstado, Modulos.WebServices_BPM);
                if (e.Source.Equals("LuminiBPM"))
                    throw e;
            }
            finally { }
        }

        /// <summary>
        /// Seteo el estado del matarial academico como Publicado Interno
        /// </summary>
        /// <param name="idMaterialAcademico"></param>
        /// <param name="userName"></param>
        /// <param name="origen"></param>
        /// <param name="activo"></param>
        /// <param name="comercializacion"></param>
        /// <param name="registracion"></param>
        public static void Publicar_Interior(object materialAcademico, object userName)
        {
            try
            {
                MaterialAcademico _Entity = (MaterialAcademico)materialAcademico;
                TipoMaterial _TM_Ent = (new TipoMaterialManager()).Get(_Entity.IdTipoMaterial);

                if ((new OrigenManejador()).IsOrigenIAE(_Entity.IdOrigen))
                {
                    ValidarDocumento(_Entity);

                    if (!_Entity.MaterialProvisorio && _TM_Ent.CedeDerechos == 1)
                    {
                        Exception _newEx = new Exception("El Material no cumple con los requisitos para enviarse a Publicar Interior <br> El tipo de material requiere registración");
                        _newEx.Source = "LuminiBPM";
                        throw _newEx;
                    }
                }

                if (!_Entity.Activo)
                {
                    Exception _newEx = new Exception("El Material no cumple con los requisitos para enviarse a Publicar Interior <br> El mismo debe estar activo");
                    _newEx.Source = "LuminiBPM";
                    throw _newEx;
                }

                ControlarVersionesPorCambioDeEstado(EnumEstadosDeProcesos.Estados.Publicado_Interior, _Entity, userName);

                //Empieza el proceso de cambio de estado
                if (WebConfigEntity.GetValueByKay(KEYs.ACTIVAR_BPM).Equals("0"))
                {
                    (new CambiarEstadoDataAccess()).CambiarEstado(_Entity.Id, EnumEstadosDeProcesos.Estados.Publicado_Interior);
                }
                else
                {
                    GestionMaterialAcademicoService _srv = BPM_Connection(userName);

                    bool _isOrigenIAE = (new OrigenManejador()).IsOrigenIAE(_Entity.IdOrigen);
                    string _nombreMaterial = _TM_Ent.Descripcion;
                    EnumEstadosDeProcesos.Estados _estado = ((EnumEstadosDeProcesos.Estados)_Entity.IdEstado);

                    string _folderId = GetFolderByTrace(_Entity.Id);

                    switch (_estado)
                    {
                        case EnumEstadosDeProcesos.Estados.Borrador:
                            _srv.Borradorau_aVerificar(_folderId, _Entity.TieneConvenio.Value);
                            break;

                        case EnumEstadosDeProcesos.Estados.Verificar:
                            _srv.EsperandoVerificacionau_AprobarMaterial(_folderId, _Entity.MaterialProvisorio, (_TM_Ent.ISBN.Value == 1) ? true : false, EnumEstadosDeProcesos.AmbitoPublicacion.PublicadoInterior.ToString());
                            break;
                    }
                }
            }
            catch (Exception e)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", e.Message, e.StackTrace), Procesos.BPM_CambioEstado, Modulos.WebServices_BPM);
                if (e.Source.Equals("LuminiBPM"))
                    throw e;
            }
            finally { }
        }

        /// <summary>
        /// Envio la madificación del material al BPM
        /// </summary>
        /// <param name="materialAcademico"></param>
        /// <param name="userName"></param>
        public static void EditBPM(object materialAcademico, object userName)
        {
            try
            {
                if (!((MaterialAcademico)materialAcademico).Activo)
                    return;

                //si esta desctivado el bpm desde el webconfig cancelo el proceso
                if (WebConfigEntity.GetValueByKay(KEYs.ACTIVAR_BPM).Equals("0"))
                    return;

                //Agregado por GOK 21/01/2011
                MaterialAcademico _Entity = (MaterialAcademico)materialAcademico;

                switch (((EnumEstadosDeProcesos.Estados)((MaterialAcademico)materialAcademico).IdEstado))
                {
                    case EnumEstadosDeProcesos.Estados.Registrar:


                        //Agregado por GOK 21/01/2011
                        if (WebConfigEntity.GetValueByKay(KEYs.ACTIVAR_BPM).Equals("0"))
                        {
                            (new CambiarEstadoDataAccess()).CambiarEstado(_Entity.Id, EnumEstadosDeProcesos.Estados.Verificar);
                        }
                        else
                        {
                            string _folderId = GetFolderByTrace(_Entity.Id);

                            GestionMaterialAcademicoService _srv = BPM_Connection(userName);

                            //_folderId = _srv.Borradorau_aVerificar(_folderId, _Entity.TieneConvenio.Value);
                            _folderId = _srv.EsperandoRegistracionau_Modificar(_folderId);
                            break;
                        }
                        break;
                    //Agregado por GOK 21/01/2011






                    case EnumEstadosDeProcesos.Estados.Publicado_Interior:
                        //Aca llamar al metodo del BPM ( Pendiente en BPM )


                        //Agregado por GOK 21/01/2011
                        if (WebConfigEntity.GetValueByKay(KEYs.ACTIVAR_BPM).Equals("0"))
                        {
                            (new CambiarEstadoDataAccess()).CambiarEstado(_Entity.Id, EnumEstadosDeProcesos.Estados.Verificar);
                        }
                        else
                        {
                            string _folderId = GetFolderByTrace(_Entity.Id);

                            GestionMaterialAcademicoService _srv = BPM_Connection(userName);

                            //_folderId = _srv.Borradorau_aVerificar(_folderId, _Entity.TieneConvenio.Value);
                            _folderId = _srv.PublicadoInteriorau_Modificar(_folderId);
                            break;
                        }
                        break;
                    //Agregado por GOK 21/01/2011





                    //agregado por GOK 21/01/2011
                    case EnumEstadosDeProcesos.Estados.Publicado:

                        //Agregado por GOK 21/01/2011
                        if (WebConfigEntity.GetValueByKay(KEYs.ACTIVAR_BPM).Equals("0"))
                        {
                            (new CambiarEstadoDataAccess()).CambiarEstado(_Entity.Id, EnumEstadosDeProcesos.Estados.Verificar);
                        }
                        else
                        {
                            string _folderId = GetFolderByTrace(_Entity.Id);

                            GestionMaterialAcademicoService _srv = BPM_Connection(userName);

                            //_folderId = _srv.Borradorau_aVerificar(_folderId, _Entity.TieneConvenio.Value);
                            _folderId = _srv.Publicadoau_Modificar(_folderId);
                            break;
                        }
                        break;
                    //Agregado por GOK 21/01/2011

                    //Exception _newEx = new Exception("Falta el metodo en el BPM");
                    //throw _newEx;
                    //break;
                }
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Procesos.Modificacion, Modulos.BPM);
                if (ex.Source.Equals("LuminiBPM"))
                    throw ex;
            }
            finally
            { }
        }

        /// <summary>
        /// Inactiva el material en el BPM
        /// </summary>
        /// <param name="materialAcademico"></param>
        /// <param name="userName"></param>
        public static void InactivarMaterialBPM(object materialAcademico, object userName)
        {
            try
            {
                //si esta desctivado el bpm desde el webconfig cancelo el proceso
                if (WebConfigEntity.GetValueByKay(KEYs.ACTIVAR_BPM).Equals("0"))
                    return;

                MaterialAcademico _Entity = (MaterialAcademico)materialAcademico;
                if (_Entity.Activo)
                    return;

                string _folderId = GetFolderByTrace(_Entity.Id);

                GestionMaterialAcademicoService _srv = BPM_Connection(userName);

                switch (((EnumEstadosDeProcesos.Estados)_Entity.IdEstado))
                {

                    case EnumEstadosDeProcesos.Estados.Borrador:
                        _srv.Borradorau_BajaMaterial(_folderId);
                        break;

                    case EnumEstadosDeProcesos.Estados.Verificar:
                        _srv.EsperandoVerificacionau_BajaMaterial(_folderId);
                        break;

                    case EnumEstadosDeProcesos.Estados.Revisar:
                        _srv.EsperandoVerificacionau_BajaMaterial(_folderId);
                        break;

                    case EnumEstadosDeProcesos.Estados.Registrar:
                        _srv.EsperandoRegistracionau_BajaMaterial(_folderId);
                        break;

                    case EnumEstadosDeProcesos.Estados.Publicado_Interior:
                        _srv.PublicadoInteriorau_BajaMaterial(_folderId);
                        break;

                    case EnumEstadosDeProcesos.Estados.Publicado:
                        _srv.Publicadoau_BajaMaterial(_folderId);
                        break;
                }
            }
            catch (Exception ex)
            {
                ex.Source = "ServicioBPM_BAJA";
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Procesos.BPM, Modulos.BPM);
            }
            finally { }
        }

        /// <summary>
        /// Genero el trace para el servicio de bpm
        /// </summary>
        static void GrabarTrace(string _folderId, int idMaterial)
        {
            try
            {
                ServiciosWebClient _newTrace = new ServiciosWebClient();
                //_newTrace.GuardarNuevoTrace(idMaterial, Modulos.MaterialesAcademicos.ToString(), ServiciosExternos.LUMINI, _folderId);
                //Modificacion GOK 17/01/2011
                _newTrace.GuardarNuevoTrace(idMaterial, Modulos.MaterialAcademico.ToString(), ServiciosExternos.BPM, _folderId);
            }
            catch (Exception e)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", e.Message, e.StackTrace), Procesos.BPM_CambioEstado, Modulos.WebServices_BPM);
                if (e.Source.Equals("LuminiBPM"))
                    throw e;
            }
            finally { }
        }

        /// <summary>
        /// Recupero el folder id según la entidad y el servicio
        /// </summary>
        /// <param name="idMaterialAcademico"></param>
        /// <returns></returns>
        public static string GetFolderByTrace(object idMaterialAcademico)
        {
            //return (new ServiciosWebClient()).GetIdExterno((int)idMaterialAcademico, Modulos.MaterialesAcademicos.ToString(), ServiciosExternos.LUMINI);
            ////Modificacion GOK 20/01/2011
            return (new ServiciosWebClient()).GetIdExterno((int)idMaterialAcademico, Modulos.MaterialAcademico.ToString(), ServiciosExternos.BPM);
        }

        /// <summary>
        /// Valido que exista el documento
        /// </summary>
        /// <param name="entity"></param>
        static void ValidarDocumento(MaterialAcademico entity)
        {
            try
            {
                if ((new TipoMaterialManager()).RequerieDocumento(entity.IdTipoMaterial))
                {
                    //Valido que exista el doc
                    if (entity.Documento == null)
                    {
                        Exception _newEx = new Exception("Se requiere un documento");
                        _newEx.Source = "LuminiBPM";
                        throw _newEx;
                    }
                }
            }
            catch (Exception e)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", e.Message, e.StackTrace), Procesos.BPM_CambioEstado, Modulos.WebServices_BPM);
                if (e.Source.Equals("LuminiBPM"))
                    throw e;
            }
            finally { }
        }

        /// <summary>
        /// Creo la conexion con el bpm
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        static GestionMaterialAcademicoService BPM_Connection(object userName)
        {
            GestionMaterialAcademicoService _srv = new GestionMaterialAcademicoService();

            _srv.Url = WebConfigEntity.GetValueByKay(KEYs.BPM_URL);
            _srv.SessionIdSoapHeaderValue = new SessionIdSoapHeader();
            _srv.Login(userName.ToString(), WebConfigEntity.GetValueByKay(KEYs.PASSWORD_BPM));

            return _srv;
        }

        /// <summary>
        /// Validos las versiones anteriores según el estado de la versión actual
        /// </summary>
        /// <param name="idEstado"></param>
        /// <param name="materialAcademico"></param>
        static void ControlarVersionesPorCambioDeEstado(EnumEstadosDeProcesos.Estados estadoNuevo, MaterialAcademico materialAcademico, object userName)
        {
            try
            {
                switch (estadoNuevo)
                {
                    case EnumEstadosDeProcesos.Estados.Publicado:
                    case EnumEstadosDeProcesos.Estados.Publicado_Interior:
                    case EnumEstadosDeProcesos.Estados.Registrar:

                        var _rVersiones = from vMa in (new MaterialAcademicoManager()).GetVersiones(materialAcademico.Id)
                                          where vMa.Activo
                                          orderby vMa.Version descending
                                          select vMa;

                        if (_rVersiones.Count() > 0)
                        {
                            MaterialAcademico _Ma = (new MaterialAcademicoManager()).Get(_rVersiones.ElementAt(0).Id);
                            _Ma.IsVersionAnterior = true;
                            _Ma.Activo = false;

                            (new MaterialAcademicoManager()).Update(_Ma, "BPM_CAMBIO_ESTADO", "BPM_CAMBIO_ESTADO");
                            InactivarMaterialBPM(_Ma, userName);

                            //no es requerido llamar el matodo de modificación del bpm, ya que el dar de baja en bpm realiza la baja en siplac
                            //EditBPM(_Ma, userName); 
                        }
                        break;
                }
            }
            catch (Exception e)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", e.Message, e.StackTrace), Procesos.BPM_CambioEstado, Modulos.WebServices_BPM);
                if (e.Source.Equals("LuminiBPM"))
                    throw e;
            }
            finally { }
        }

        /// <summary>
        /// Este método interactúa con el ws del bpm para dar de alta una persona en RH
        /// </summary>
        /// <param name="persona"></param>
        /// <param name="userName"></param>
        public static void AltaPersona(Persona persona, string userName)
        {
            ServiciosWebClient _srv = new ServiciosWebClient();
            _srv.AltaPersona(MappingPersonaBPM(persona), userName, ServiciosExternos.LUMINI);
        }

        static Lumini.DataAccess.PAC_Ws.PersonaStandar MappingPersonaBPM(Persona persona)
        {
            Lumini.DataAccess.PAC_Ws.PersonaStandar personaStandar = new Lumini.DataAccess.PAC_Ws.PersonaStandar();

            personaStandar.Academico = persona.Academico;
            personaStandar.Activo = true;
            personaStandar.Apellido = persona.Apellidos;
            personaStandar.Documento = persona.Documento;
            personaStandar.FechaNacimiento = persona.FechaNacimiento;
            personaStandar.IdTipoDocumento = (int)persona.idTipoDocumento;
            personaStandar.IdTipoPersona = 0;
            personaStandar.Mail = persona.Email;
            personaStandar.Nacionalidad = (new PaisManejador()).Get(persona.IdPais).Descripcion;
            personaStandar.Nombre = persona.PrimerNombre;
            personaStandar.Procedencia = persona.Procedencia;
            personaStandar.SegundoNombre = persona.SegundoNombre;
            if (persona.Sexo == Convert.ToInt32(WebConfigEntity.GetValueByKay(KEYs.ID_SEXO_RH_MASCULINO)))
                personaStandar.Sexo = "Masculino";
            else if (persona.Sexo == Convert.ToInt32(WebConfigEntity.GetValueByKay(KEYs.ID_SEXO_RH_FEMENINO)))
                personaStandar.Sexo = "Femenino";
            personaStandar.TipoDocumento = (new TipoDocumentoManager()).Get((int)persona.idTipoDocumento).Nombre;
            personaStandar.TipoPersona = WebConfigEntity.GetValueByKay(KEYs.NOMBRE_TIPO_PERSONA);

            return personaStandar;
        }

        /// <summary>
        /// Pasa un material al estado de "Baja Material". Se puede pasar a ese estado final(archivado) desde el
        /// estado "PublicadoInterior" y desde el estado "Registrar"
        /// </summary>
        /// <param name="contextoPublicacion">Es el estado actual en el que se encuentra el material en el bpm</param>
        /// <param name="parentFolderId">Es el Parent FolderID del material académico en el BPM</param>
        public static void InactivarMaterialWorkflow(string contextoPublicacion, string parentFolderId)
        {
            try
            {
                //si esta desctivado el bpm desde el webconfig cancelo el proceso
                if (WebConfigEntity.GetValueByKay(KEYs.ACTIVAR_BPM).Equals("0"))
                    return;

                string usuarioUpdateMA = System.Convert.ToString(System.Configuration.ConfigurationSettings.AppSettings["usuarioUpdateMA"]);
                GestionMaterialAcademicoService _srv = BPM_Connection(usuarioUpdateMA);

                switch (contextoPublicacion)
                {
                    case "PublicadoInterior":
                        _srv.PublicadoInteriorau_BajaMaterial(parentFolderId);
                        break;

                    case "Registrar":
                        _srv.EsperandoRegistracionau_BajaMaterial(parentFolderId);
                        break;
                }
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Procesos.BPM, Modulos.BPM);
            }
            finally { }
        }

        public static void CambiarEstadoWorkflow(string contextoPublicacion, string parentFolderId, bool requiereRegistracion)
        {
            try
            {
                //si esta desctivado el bpm desde el webconfig cancelo el proceso
                if (WebConfigEntity.GetValueByKay(KEYs.ACTIVAR_BPM).Equals("0"))
                    return;

                string usuarioUpdateMA = System.Convert.ToString(System.Configuration.ConfigurationSettings.AppSettings["usuarioUpdateMA"]);
                GestionMaterialAcademicoService _srv = BPM_Connection(usuarioUpdateMA);

                switch (contextoPublicacion)
                {

                    case "Registrar":
                        _srv.PublicadoInteriorau_Publicar(parentFolderId, requiereRegistracion);
                        break;

                    case "PublicadoExterior":
                        _srv.EsperandoRegistracionau_Registrar(parentFolderId);
                        break;
                }
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Procesos.BPM, Modulos.BPM);
            }
            finally { }
        }

    }
}
