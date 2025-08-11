using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Collections;
using System.Collections.Generic;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Security;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.BusinessEntities;
using iTextSharp.text;
using Lumini.Interop.Exceptions;
using System.IO;

namespace Lumini.PageControllers
{
    public class MaterialAcademicoControllers : PaginaAbstracta
    {

        #region Mensajes campos obligatorios

        public const string CAMPOS_OBLIGATORIOS = "Debe completar los campos obligatorios";

        #endregion


        /// <summary>
        /// Valido si el usuario puede ver los materiales de tipo Teaching Note
        /// </summary>
        /// <param name="materialAcademico"></param>
        /// <returns></returns>
        public bool Validar_Teaching_Note(MaterialAcademico materialAcademico)
        {
            if (!(new MaterialAcademicoManager()).is_TeachingNote(materialAcademico))
                return true;

            return ActivarFuncionByName(WebConfigEntity.GetValueByKay(KEYs.TEACHING_NOTE_FUNCION_REFERENTE));

        }

        /// <summary>
        /// Aplico la seguridad al boton editar
        /// </summary>
        /// <param name="btnEditar"></param>
        public void ValidarEdicion(object btnEditar, MaterialAcademico materialAcademico)
        {
            if (!PermitirEditar())
            {
                ((System.Web.UI.WebControls.Button)btnEditar).Visible = false;
                return;
            }

            if (!UserIsOwner() && !(new MaterialAcademicoManager()).IsOwner(materialAcademico, (new SecurityManager()).GetUserByLogonName(HttpContext.Current.User.Identity.Name)))
            {
                if ((new MaterialAcademicoManager()).PermitirEditar(materialAcademico))
                {
                    ((System.Web.UI.WebControls.Button)btnEditar).Visible = false;
                    return;
                }
            }

            ((System.Web.UI.WebControls.Button)btnEditar).Visible = true;
        }

        /// <summary>
        /// Valido si el boton esta permitido para el proceso requerido
        /// </summary>
        /// <param name="buttonCtrl"></param>
        /// <param name="proceso"></param>
        public void ValidarBotoneCambioEstado(object buttonCtrl, EnumEstadosDeProcesos.Estados btn_accion, MaterialAcademico materialAcademico)
        {
            Button _btn = ((System.Web.UI.WebControls.Button)buttonCtrl);
            _btn.Visible = false;

            if (materialAcademico.Id == 0)
                return;

            switch (btn_accion)
            {
                #region <Muestro o oculto el boton que envia a verificar  >

                case EnumEstadosDeProcesos.Estados.Verificar:
                    ActivarControlByRol(_btn);

                    if (!_btn.Visible)
                        return;

                    if (UserIsOwner() || (new MaterialAcademicoManager()).IsOwner(materialAcademico, (new SecurityManager()).GetUserByLogonName(HttpContext.Current.User.Identity.Name)))
                    {
                        if ((new MaterialAcademicoManager()).PermitirEnviarAVerificar(materialAcademico))
                        {
                            _btn.Visible = true;
                            return;
                        }
                        else
                            _btn.Visible = false;
                    }
                    else
                        _btn.Visible = false;

                    break;

                #endregion

                #region < Muestro o oculto el boton que envia a Revisar >

                case EnumEstadosDeProcesos.Estados.Revisar:
                    ActivarControlByRol(_btn);

                    if (!_btn.Visible)
                        return;

                    if (UserIsOwner() || (new MaterialAcademicoManager()).IsOwner(materialAcademico, (new SecurityManager()).GetUserByLogonName(HttpContext.Current.User.Identity.Name)))
                    {
                        if ((new MaterialAcademicoManager()).PermitirEnviarARevisar(materialAcademico))
                        {
                            _btn.Visible = true;
                            return;
                        }
                        else
                            _btn.Visible = false;
                    }
                    else
                        _btn.Visible = false;
                    break;

                #endregion

                #region < Muestro o oculto el boton que envia a Registrar >

                case EnumEstadosDeProcesos.Estados.Registrar:
                    ActivarControlByRol(_btn);

                    if (!_btn.Visible)
                        return;

                    if (UserIsOwner() || (new MaterialAcademicoManager()).IsOwner(materialAcademico, (new SecurityManager()).GetUserByLogonName(HttpContext.Current.User.Identity.Name)))
                    {
                        if ((new MaterialAcademicoManager()).PermitirEnviarARegistrar(materialAcademico))
                        {
                            _btn.Visible = true;
                            return;
                        }
                        else
                            _btn.Visible = false;
                    }
                    else
                        _btn.Visible = false;
                    break;

                #endregion

                #region < Muestro o oculto el boton que envia a Publicado_Interior >

                case EnumEstadosDeProcesos.Estados.Publicado_Interior:
                    ActivarControlByRol(_btn);

                    if (!_btn.Visible)
                        return;

                    if (UserIsOwner() || (new MaterialAcademicoManager()).IsOwner(materialAcademico, (new SecurityManager()).GetUserByLogonName(HttpContext.Current.User.Identity.Name)))
                    {
                        if ((new MaterialAcademicoManager()).PermitirEviarAPublicadoInteriror(materialAcademico))
                        {
                            _btn.Visible = true;
                            return;
                        }
                        else
                            _btn.Visible = false;
                    }
                    else
                        _btn.Visible = false;
                    break;

                #endregion

                #region < Muestro o oculto el boton que envia a Publicar >

                case EnumEstadosDeProcesos.Estados.Publicado:
                    ActivarControlByRol(_btn);

                    if (!_btn.Visible)
                        return;

                    if (UserIsOwner() || (new MaterialAcademicoManager()).IsOwner(materialAcademico, (new SecurityManager()).GetUserByLogonName(HttpContext.Current.User.Identity.Name)))
                    {
                        if ((new MaterialAcademicoManager()).PermitirEnviarAPublicar(materialAcademico))
                        {
                            _btn.Visible = true;
                            return;
                        }
                        else
                            _btn.Visible = false;
                    }
                    else
                        _btn.Visible = false;

                    break;

                    #endregion
            }

        }

        /// <summary>
        /// Valido si el control puede estar visible si según la posision owner del usuario
        /// </summary>
        /// <param name="ctrol"></param>
        /// <param name="mat erialAcademico"></param>
        public void VisualizarBotonesByOwner(object ctrol, MaterialAcademico materialAcademico)
        {
            if (materialAcademico.Id == 0)
            {
                ((System.Web.UI.WebControls.WebControl)ctrol).Visible = true;
                return;
            }

            if ((new MaterialAcademicoManager()).IsOwner(materialAcademico, (new SecurityManager()).GetUserByLogonName(HttpContext.Current.User.Identity.Name)) || UserIsOwner())
            {
                ((System.Web.UI.WebControls.WebControl)ctrol).Visible = true;
            }
            else
                ((System.Web.UI.WebControls.WebControl)ctrol).Visible = false; ;
        }

        /// <summary>
        /// /// Controla la visualización del control CHKAutorizacionEmpresaPICtrl
        /// </summary>
        /// <param name="CHKAutorizacionEmpresaPICtrl"></param>
        /// <param name="origenCtrol"></param>
        public static void VisualizarAutorizacionUso(CheckBox CHKAutorizacionEmpresaPICtrl, DropDownList origenCtrol)
        {
            CHKAutorizacionEmpresaPICtrl.Visible = (new OrigenManejador()).IsOrigenIAE(int.Parse(origenCtrol.SelectedValue.ToString())) ? false : true;
        }

        /// <summary>
        /// Controla la visualización del control CHKConvenioComercializacion
        /// </summary>
        /// <param name="CHKConvenioComercializacionCtrl"></param>
        /// <param name="origenCtrl"></param>
        public static void VisualizarConvenioComercializacion(CheckBox CHKConvenioComercializacionCtrl, DropDownList origenCtrl)
        {
            //Si no tengo un origen seleccionado
            if (origenCtrl.SelectedIndex == -1 || origenCtrl.SelectedValue == "0")
            {
                CHKConvenioComercializacionCtrl.Visible = true;
                //CHKConvenioComercializacionCtrl.Checked = false;
                CHKConvenioComercializacionCtrl.Enabled = false;
                return;
            }

            //Si el origen es IAE
            if ((new OrigenManejador()).IsOrigenIAE(int.Parse(origenCtrl.SelectedValue)))
            {
                CHKConvenioComercializacionCtrl.Visible = false;
                return;
            }

            //Si el origen es <> IAE y tiene convenio
            if ((new OrigenManejador()).Get(int.Parse(origenCtrl.SelectedValue)).TieneConvenio)
            {
                CHKConvenioComercializacionCtrl.Visible = true;
                //CHKConvenioComercializacionCtrl.Checked = true;
                CHKConvenioComercializacionCtrl.Enabled = true;
                return;
            }

            //Valor por defecto
            CHKConvenioComercializacionCtrl.Visible = true;
            //CHKConvenioComercializacionCtrl.Checked = false;
            CHKConvenioComercializacionCtrl.Enabled = false;
        }

        /// <summary>
        /// valido si el control de copiar ficha puede estar visible
        /// </summary>
        /// <param name="materialAcademico"></param>
        public void VisualizarCopiarFicha_GenerarVersion(object btnCtrolFicha, object btnCtrolVersion, MaterialAcademico materialAcademico)
        {
            try
            {
                switch (((EnumEstadosDeProcesos.Estados)materialAcademico.IdEstado))
                {
                    case EnumEstadosDeProcesos.Estados.Borrador:
                    case EnumEstadosDeProcesos.Estados.Sin_Estado:
                    case EnumEstadosDeProcesos.Estados.Revisar:
                    case EnumEstadosDeProcesos.Estados.Verificar:
                    case EnumEstadosDeProcesos.Estados.Registrar:
                        ((System.Web.UI.WebControls.WebControl)btnCtrolVersion).Visible = false;
                        break;

                    default:
                        (new MaterialAcademicoManager()).ValidarNuevaVersion((new MaterialAcademicoManager()).GetList(), materialAcademico.Id);
                        VisualizarBotonesByOwner(btnCtrolVersion, materialAcademico);
                        return;
                }
            }
            catch (Exception ex)
            {
                ((System.Web.UI.WebControls.WebControl)btnCtrolVersion).Visible = false;
            }
            finally
            {
                if (materialAcademico.Id == 0)
                    ((System.Web.UI.WebControls.WebControl)btnCtrolFicha).Visible = false;
                else
                {
                    switch (((EnumEstadosDeProcesos.Estados)materialAcademico.IdEstado))
                    {
                        case EnumEstadosDeProcesos.Estados.Borrador:
                        case EnumEstadosDeProcesos.Estados.Sin_Estado:
                        case EnumEstadosDeProcesos.Estados.Revisar:
                        case EnumEstadosDeProcesos.Estados.Verificar:
                        case EnumEstadosDeProcesos.Estados.Registrar:
                            ((System.Web.UI.WebControls.WebControl)btnCtrolVersion).Visible = false;
                            break;

                        default:
                            ((System.Web.UI.WebControls.WebControl)btnCtrolFicha).Visible = true;
                            break;
                    }

                }
            }
        }

        /// <summary>
        /// Valido las colomnas dela grilla autoria 
        /// </summary>
        /// <param name="grdViewCtrol"></param>
        /// <param name="ddlTipoMaterialCtrl"></param>
        public static void VisualizarColumnaContratoCesion(GridView gridAutoriaCtrl, DropDownList ddlTipoMaterialCtrl, DropDownList ddlOrigen)
        {
            bool _valor = true;
            if (!(new OrigenManejador()).IsOrigenIAE(int.Parse(ddlOrigen.SelectedValue)))
            {
                _valor = false;
            }
            else
            {
                //Cede derechos
                if ((new TipoMaterialManager()).CedeDerechos(ddlTipoMaterialCtrl.SelectedValue) == Lumini.BusinessLogic.Enumeraciones.EmunAmbitosTipoMaterial.No)
                    _valor = false;
            }

            foreach (object _o in gridAutoriaCtrl.Columns)
            {
                switch (_o.GetType().ToString())
                {
                    case "System.Web.UI.WebControls.TemplateField":
                        if (((TemplateField)_o).HeaderText.Equals("Contrato de Cesión"))
                            ((TemplateField)_o).Visible = _valor;
                        break;
                }
            }
        }

        /// <summary>
        /// Controla la visualización del control CHKMatarialProvisorio
        /// </summary>
        /// <param name="CHKMatarialProvisorio"></param>
        /// <param name="ddlOrigen"></param>
        /// <param name="ddlTipoMaterial"></param>
        public static void VisualizarMatarialProvisorio(CheckBox CHKMatarialProvisorio, DropDownList ddlOrigen, DropDownList ddlTipoMaterial, MaterialAcademico materialAcademico)
        {
            CHKMatarialProvisorio.Visible = false;
            //CHKMatarialProvisorio.Checked = false;
            if ((new OrigenManejador()).IsOrigenIAE(int.Parse(ddlOrigen.SelectedValue)) && (new TipoMaterialManager()).isMaterialProvisorio(ddlTipoMaterial.SelectedValue))
            {
                switch (((EnumEstadosDeProcesos.Estados)materialAcademico.IdEstado))
                {
                    case EnumEstadosDeProcesos.Estados.Sin_Estado:
                    case EnumEstadosDeProcesos.Estados.Borrador:
                    case EnumEstadosDeProcesos.Estados.Verificar:
                    case EnumEstadosDeProcesos.Estados.Revisar:
                    case EnumEstadosDeProcesos.Estados.Publicado_Interior:
                        CHKMatarialProvisorio.Visible = true;
                        break;
                }

            }
        }

        /// <summary>
        /// Valido el estado de la solapa documentos
        /// </summary>
        /// <param name="panelDocumento"></param>
        /// <param name="autorizacionUso"></param>
        public static void VisualizarDocumento(object panelDocumento, MaterialAcademico materialacademico)
        {
            //opera sobre los controles de ajax y telerik
            switch (panelDocumento.GetType().ToString())
            {
                case "System.Web.UI.WebControls.Panel":
                    if ((new OrigenManejador()).IsOrigenIAE(materialacademico.IdOrigen))
                        ((System.Web.UI.WebControls.Panel)panelDocumento).Visible = true;
                    else
                        ((System.Web.UI.WebControls.Panel)panelDocumento).Visible = (materialacademico.AutorizacionUsoProf == null) ? false : materialacademico.AutorizacionUsoProf.Value;

                    break;
            }

        }

        /// <summary>
        /// Controlo la visualización del documento operativo
        /// </summary>
        /// <param name="pnlDocumentoWord"></param>
        /// <param name="materialAcademico"></param>
        public void VisualizarDocumentoOperativo(object pnlDocumentoWord, object btnctrol, MaterialAcademico materialAcademico)
        {
            if (!UserIsOwner() && !(new MaterialAcademicoManager()).IsOwner(materialAcademico, (new SecurityManager()).GetUserByLogonName(HttpContext.Current.User.Identity.Name)))
            {
                ((System.Web.UI.WebControls.WebControl)pnlDocumentoWord).Visible = false;
                ((System.Web.UI.WebControls.WebControl)btnctrol).Visible = false;
            }

        }

        /// <summary>
        /// Controlo la visualización de la pestaña registración
        /// </summary>
        /// <param name="panelRegistracion"></param>
        /// <param name="materialAcademico"></param>
        public void VisualizarRegistracion(object panelRegistracion, MaterialAcademico materialAcademico, DropDownList ddlTipoMaterialCtrl)
        {


            bool _valor = (ActivarFuncionByName("tabRegistracion"));
            //Cede derechos
            if ((new TipoMaterialManager()).CedeDerechos(ddlTipoMaterialCtrl.SelectedValue) == Lumini.BusinessLogic.Enumeraciones.EmunAmbitosTipoMaterial.No)
                _valor = false;


            //opera sobre los controles de ajax y telerik
            switch (panelRegistracion.GetType().ToString())
            {
                case "AjaxControlToolkit.TabPanel":
                    if (!(new OrigenManejador()).IsOrigenIAE(materialAcademico.IdOrigen))
                        ((AjaxControlToolkit.TabPanel)panelRegistracion).Visible = false;
                    else
                        ((AjaxControlToolkit.TabPanel)panelRegistracion).Visible = _valor;
                    break;
            }
        }

        /// <summary>
        /// Controlo la visualización de la pestaña Foto
        /// </summary>
        /// <param name="panelRegistracion"></param>
        /// <param name="materialAcademico"></param>
        public static void VisualizarSolapaFoto(object panelFoto, MaterialAcademico materialAcademico, DropDownList ddlTipoMaterialCtrl, TextBox txtURL)
        {
            bool _valor = false;
            if (Convert.ToInt32(ddlTipoMaterialCtrl.SelectedValue) == Convert.ToInt32(WebConfigEntity.GetValueByKay(KEYs.LIBRO_TIPO_MATERIAL_ID)))
                _valor = true;
            else if (Convert.ToInt32(ddlTipoMaterialCtrl.SelectedValue) == Convert.ToInt32(WebConfigEntity.GetValueByKay(KEYs.ARTICULO_TIPO_MATERIAL_ID)))
                _valor = true;
            else
            {
                materialAcademico.Foto = null;
                materialAcademico.FotoExtension = string.Empty;
                txtURL.Text = string.Empty;
            }

            //opera sobre los controles de ajax y telerik
            switch (panelFoto.GetType().ToString())
            {
                case "AjaxControlToolkit.TabPanel":
                    ((AjaxControlToolkit.TabPanel)panelFoto).Visible = _valor;
                    break;
            }
        }

        /// <summary>
        /// Retorno si se debe mostar el check de firma de cesión según la mencion
        /// </summary>
        /// <param name="idMencion"></param>
        /// <returns></returns>
        public static bool MostarCheckBoxCecionContraro(object idMencion)
        {
            return (new MencionManager()).FirmaContrato(idMencion);
        }

        /// <summary>
        /// /// Controla el estado y asigna el valor al txtCodigoMA
        /// </summary>
        /// <param name="CodigoMACtrl"></param>
        /// <param name="tipoMaterialCtrl"></param>
        /// <param name="origenCtrl"></param>
        /// <param name="idiomaCtrol"></param>
        /// <param name="areasSeleccionadasCtrl"></param>
        public void AsignarCodigoMA(TextBox CodigoMACtrl, DropDownList tipoMaterialCtrl, DropDownList origenCtrl, DropDownList idiomaCtrol, ListBox areasSeleccionadasCtrl, MaterialAcademico materialAcademico)
        {
            if (materialAcademico.Id > 0)
            {
                CodigoMACtrl.Text = (new MaterialAcademicoManager()).Get(materialAcademico.Id).Codigo;
                if ( UserIsOwner())
                    CodigoMACtrl.ReadOnly = false;
                return;
            }

            // Si es origen no IAE sale y no hace nada
            if (!(new OrigenManejador()).IsOrigenIAE(int.Parse(origenCtrl.SelectedValue)))
                return;

            List<int> _areas = new List<int>();

            foreach (System.Web.UI.WebControls.ListItem _item in areasSeleccionadasCtrl.Items)
                _areas.Add(int.Parse(_item.Value));

            int _numMaterial = 0;
            string _cod = (new MaterialAcademicoManager()).GenerarCodigoMaterialAcademico(int.Parse(origenCtrl.SelectedValue),
                                                                                          int.Parse(tipoMaterialCtrl.SelectedValue),
                                                                                          _areas,
                                                                                          int.Parse(idiomaCtrol.SelectedValue),
                                                                                          out _numMaterial);
            CodigoMACtrl.ReadOnly = true;
            CodigoMACtrl.Text = _cod;
            materialAcademico.NumeroMaterial = _numMaterial;
        }

        /// <summary>
        /// Envia a grabar el material academico
        /// </summary>
        /// <param name="materialAcademico"></param>
        public static void Save(MaterialAcademico materialAcademico, object abstact, object activo, object alfabetizacion, object autorizacionEmpresaPI, object autorizacionEmpresaProfesor,
                                object autorizacionUsoPI, object autorizacionUsoProf, object catalogacion, object codigo, object documento, object documentoPdf,
                                object empresaProtagonista, object fechaCatCopyRight, object fechaEscritura, object fechaImpresionACES,
                                object fechaOcurrencia, object fechaRevisionActualizacion, object fechaVto, object idCantidadEmpleados, object idCiudad,
                                object idFacturacionAnual, object idFuenteContexto, object idIdioma, object idIndustria, object idOrigen, object idPais, object idPersonaCreacion,
                                object idRegion, object idTipoMaterial, object idTipoTituloAplicacion, object isbn, object linkRelacionado,
                                object materialProvisorio, object nroPaginas, object numeroMaterial, object observaciones, object paginaDesde, object paginaHasta, object resguardoObra,
                                object resguardoTitulo, object tiempoProcesoPublicacion, object tieneConvenio, object titulo, object version, object regeneraDoc, object url,
                                object chkNovedad, object chkDestacado, object chkExcluyeNovedad, object chkComercializable)
        {
            if (!(bool)activo)
                InactivarMaterial(materialAcademico);
            else
            {
                PuedeActivarMaterial(materialAcademico, activo);
                (new MaterialAcademicoControllers()).ValidarCamposObligatorios(materialAcademico, abstact, activo, alfabetizacion, autorizacionEmpresaPI,
                    autorizacionEmpresaProfesor, autorizacionUsoPI, autorizacionUsoProf, catalogacion, codigo, documento, documentoPdf, empresaProtagonista,
                    fechaCatCopyRight, fechaEscritura, fechaImpresionACES, fechaOcurrencia, fechaRevisionActualizacion, fechaVto, idCantidadEmpleados,
                    idCiudad, idFacturacionAnual, idFuenteContexto, idIdioma, idIndustria, idOrigen, idPais, idPersonaCreacion, idRegion, idTipoMaterial,
                    idTipoTituloAplicacion, isbn, linkRelacionado, materialProvisorio, nroPaginas, numeroMaterial, observaciones, paginaDesde, paginaHasta,
                    resguardoObra, resguardoTitulo, tiempoProcesoPublicacion, tieneConvenio, titulo, version, regeneraDoc, url);

                if ((string)idTipoMaterial != "14" || !IsOrigenIae(idOrigen))
                {
                    ValidarResumen(abstact, titulo, idOrigen);
                    ValidarAutorias(materialAcademico, idOrigen);
                }

                ValidarAlfabetizacion(alfabetizacion, titulo);
                materialAcademico = FillMaterialAcademico(materialAcademico, abstact, activo, alfabetizacion, autorizacionEmpresaPI,
                    autorizacionEmpresaProfesor, autorizacionUsoPI, autorizacionUsoProf, catalogacion, codigo, documento, documentoPdf,
                    empresaProtagonista, fechaCatCopyRight, fechaEscritura, fechaImpresionACES, fechaOcurrencia, fechaRevisionActualizacion,
                    fechaVto, idCantidadEmpleados, idCiudad, idFacturacionAnual, idFuenteContexto, idIdioma, idIndustria, idOrigen,
                    idPais, idPersonaCreacion, idRegion, idTipoMaterial, idTipoTituloAplicacion, isbn, linkRelacionado, materialProvisorio,
                    nroPaginas, numeroMaterial, observaciones, paginaDesde, paginaHasta, resguardoObra, resguardoTitulo, tiempoProcesoPublicacion,
                    tieneConvenio, titulo, version, regeneraDoc, url, chkNovedad, chkDestacado, chkExcluyeNovedad, chkComercializable);
                if (materialAcademico.IdOrigen == 80 && (materialAcademico.IdTipoMaterial == 4 || materialAcademico.IdTipoMaterial == 3))
                {
                    string filePath = ConfigurationManager.AppSettings["MATERIAL_IESE_DEFAULT"];
                    using (var fileDoc = new FileStream(filePath.ToString(), FileMode.Open, FileAccess.ReadWrite))
                    {
                        var buffer = new byte[fileDoc.Length];
                        fileDoc.Read(buffer, 0, (buffer.Length));
                        materialAcademico.DocumentoPDF = buffer;
                        materialAcademico.Documento = buffer;
                        materialAcademico.DocumentoNombre = "BAJAR  MATERIAL  DEL  IESE.pdf";
                    }
                }
                if (materialAcademico.Id > 0)
                    UpdateMaterial(materialAcademico, documento, documentoPdf);
                else
                    CrearMaterial(materialAcademico);
            }
        }

        /// <summary>
        /// Envia a grabar el material academico.
        /// Se sobre carga el metodo Save para validar que se encuentre generado el archivo PDF al momento de Registrar el material.
        /// </summary>
        /// <param name="materialAcademico"></param>
        public static void Save(MaterialAcademico materialAcademico, object abstact, object activo, object alfabetizacion, object autorizacionEmpresaPI, object autorizacionEmpresaProfesor,
                                object autorizacionUsoPI, object autorizacionUsoProf, object catalogacion, object codigo, object documento, object documentoPdf,
                                object empresaProtagonista, object fechaCatCopyRight, object fechaEscritura, object fechaImpresionACES,
                                object fechaOcurrencia, object fechaRevisionActualizacion, object fechaVto, object idCantidadEmpleados, object idCiudad,
                                object idFacturacionAnual, object idFuenteContexto, object idIdioma, object idIndustria, object idOrigen, object idPais, object idPersonaCreacion,
                                object idRegion, object idTipoMaterial, object idTipoTituloAplicacion, object isbn, object linkRelacionado,
                                object materialProvisorio, object nroPaginas, object numeroMaterial, object observaciones, object paginaDesde, object paginaHasta, object resguardoObra,
                                object resguardoTitulo, object tiempoProcesoPublicacion, object tieneConvenio, object titulo, object version, object regeneraDoc, object url,
                                object chkNovedad, object chkDestacado, object chkExcluyeNovedad, bool bRequierePDF, object chkComercializable)
        {
            try
            {
                if (!(bool) activo)
                    InactivarMaterial(materialAcademico);
                else
                {
                    PuedeActivarMaterial(materialAcademico, activo);
                    (new MaterialAcademicoControllers()).ValidarCamposObligatorios(materialAcademico, abstact, activo, alfabetizacion, autorizacionEmpresaPI,
                        autorizacionEmpresaProfesor, autorizacionUsoPI, autorizacionUsoProf, catalogacion, codigo, documento, documentoPdf, empresaProtagonista,
                        fechaCatCopyRight, fechaEscritura, fechaImpresionACES, fechaOcurrencia, fechaRevisionActualizacion, fechaVto, idCantidadEmpleados,
                        idCiudad, idFacturacionAnual, idFuenteContexto, idIdioma, idIndustria, idOrigen, idPais, idPersonaCreacion, idRegion, idTipoMaterial,
                        idTipoTituloAplicacion, isbn, linkRelacionado, materialProvisorio, nroPaginas, numeroMaterial, observaciones, paginaDesde, paginaHasta,
                        resguardoObra, resguardoTitulo, tiempoProcesoPublicacion, tieneConvenio, titulo, version, regeneraDoc, url);

                    if ((string)idTipoMaterial != "14" || !IsOrigenIae(idOrigen))
                    {
                        ValidarResumen(abstact, titulo, idOrigen);
                        ValidarAutorias(materialAcademico, idOrigen);
                    }

                    ValidarAlfabetizacion(alfabetizacion, titulo);
                    materialAcademico = FillMaterialAcademico(materialAcademico, abstact, activo, alfabetizacion, autorizacionEmpresaPI,
                        autorizacionEmpresaProfesor, autorizacionUsoPI, autorizacionUsoProf, catalogacion, codigo, documento, documentoPdf,
                        empresaProtagonista, fechaCatCopyRight, fechaEscritura, fechaImpresionACES, fechaOcurrencia, fechaRevisionActualizacion,
                        fechaVto, idCantidadEmpleados, idCiudad, idFacturacionAnual, idFuenteContexto, idIdioma, idIndustria, idOrigen,
                        idPais, idPersonaCreacion, idRegion, idTipoMaterial, idTipoTituloAplicacion, isbn, linkRelacionado, materialProvisorio,
                        nroPaginas, numeroMaterial, observaciones, paginaDesde, paginaHasta, resguardoObra, resguardoTitulo, tiempoProcesoPublicacion,
                        tieneConvenio, titulo, version, regeneraDoc, url, chkNovedad, chkDestacado, chkExcluyeNovedad, chkComercializable);

                    if (materialAcademico.DocumentoPDF == null && bRequierePDF)
                        throw new BusinessException("No puede grabar este material sin su correspondiente documento en PDF.");

                    if (materialAcademico.Id > 0)
                        UpdateMaterial(materialAcademico, documento, documentoPdf);
                    else
                        CrearMaterial(materialAcademico);
                }
            }
            catch (BusinessException ex)
            {
                ex.Data.Add("UserMessage", ex.Message);
                throw ex;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void CrearMaterial(MaterialAcademico materialAcademico)
        {
            (new MaterialAcademicoManager()).Insert(materialAcademico, (new SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name), HttpContext.Current.User.Identity.Name);
            BPM.Manager.Borrador(materialAcademico, (new SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name));
        }

        public static void UpdateMaterial(MaterialAcademico materialAcademico, object documento, object documentoPdf)
        {
            var regeneraPdf = (!(new MaterialAcademicoManager()).DocumentoComparer(documento, materialAcademico.DocumentoPersistente, documentoPdf));

            (new MaterialAcademicoManager()).Update(materialAcademico, (new SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name), HttpContext.Current.User.Identity.Name);
            BPM.Manager.EditBPM(materialAcademico, (new SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name));

            if (!regeneraPdf) return;

            //Regenero el pie de pagina
            if (materialAcademico.RegeneraDoc && (new MaterialAcademicoManager()).IsDocumentoWord(materialAcademico))
                Interop.WordTools.AddHeaderToFooters(materialAcademico.Id);

            //regenero el pdf si el documento asignado es de tipo msWord
            if ((new MaterialAcademicoManager()).IsDocumentoWord(materialAcademico))
                Interop.WordTools.ConvertWordToPDF(materialAcademico.Id);
        }

        public static void InactivarMaterial(MaterialAcademico materialAcademico)
        {
            materialAcademico.Activo = false;
            (new MaterialAcademicoManager()).Update(materialAcademico,
                (new SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name), HttpContext.Current.User.Identity.Name);
            //Envio al bpm la inactivación del material
            BPM.Manager.InactivarMaterialBPM(materialAcademico, (new SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name));
        }

        private static bool IsOrigenIae(object idOrigen)
        {
            var id = int.Parse(idOrigen.ToString());
            var manejador = new OrigenManejador();
            return manejador.IsOrigenIAE(id);
        }

        public static MaterialAcademico FillMaterialAcademico(MaterialAcademico materialAcademico, object abstact, object activo, object alfabetizacion, object autorizacionEmpresaPi, object autorizacionEmpresaProfesor,
                                object autorizacionUsoPi, object autorizacionUsoProf, object catalogacion, object codigo, object documento, object documentoPdf,
                                object empresaProtagonista, object fechaCatCopyRight, object fechaEscritura, object fechaImpresionAces,
                                object fechaOcurrencia, object fechaRevisionActualizacion, object fechaVto, object idCantidadEmpleados, object idCiudad,
                                object idFacturacionAnual, object idFuenteContexto, object idIdioma, object idIndustria, object idOrigen, object idPais, object idPersonaCreacion,
                                object idRegion, object idTipoMaterial, object idTipoTituloAplicacion, object isbn, object linkRelacionado,
                                object materialProvisorio, object nroPaginas, object numeroMaterial, object observaciones, object paginaDesde, object paginaHasta, object resguardoObra,
                                object resguardoTitulo, object tiempoProcesoPublicacion, object tieneConvenio, object titulo, object version, object regeneraDoc, object url,
                                object chkNovedad, object chkDestacado, object chkExcluyeNovedad, object chkComercializable)
        {
            materialAcademico.Abstract = abstact.ToString();
            materialAcademico.Activo = (bool)activo;
            materialAcademico.Alfabetizacion = Convert.ToInt16(alfabetizacion.ToString());
            materialAcademico.AutorizacionEmpresaPI = (autorizacionEmpresaPi == null || autorizacionEmpresaPi.ToString() == ControlManager.ComboValorExtra) ? null : (bool?)Convert.ToBoolean(autorizacionEmpresaPi);
            materialAcademico.AutorizacionEmpresaProfesor = (autorizacionEmpresaProfesor == null || autorizacionEmpresaProfesor.ToString() == ControlManager.ComboValorExtra) ? null : (bool?)Convert.ToBoolean(autorizacionEmpresaProfesor);
            materialAcademico.AutorizacionUsoPI = (autorizacionUsoPi == null || autorizacionUsoPi.ToString() == ControlManager.ComboValorExtra) ? null : (bool?)Convert.ToBoolean(autorizacionUsoPi);
            materialAcademico.AutorizacionUsoProf = (autorizacionUsoProf == null || autorizacionUsoProf.ToString() == ControlManager.ComboValorExtra) ? null : (bool?)Convert.ToBoolean(autorizacionUsoProf);
            materialAcademico.Catalogacion = (catalogacion != null) ? catalogacion.ToString() : null;
            materialAcademico.Codigo = codigo.ToString();
            materialAcademico.Documento = documento;
            materialAcademico.DocumentoPDF = ((new MaterialAcademicoManager()).IsDocumentoWord(materialAcademico)) ? documentoPdf : documento;
            materialAcademico.EmpresaProtagonista = (empresaProtagonista != null) ? empresaProtagonista.ToString() : null;
            materialAcademico.FechaCatalogacionCopyright = (DateTime?)fechaCatCopyRight;
            if (materialAcademico.FechaCreacion == null)
                materialAcademico.FechaCreacion = DateTime.Now;
            if (fechaEscritura == null)
                materialAcademico.FechaEscritura = null;
            else
                materialAcademico.FechaEscritura = (DateTime?)fechaEscritura;
            materialAcademico.FechaImpresionACES = (DateTime?)fechaImpresionAces;
            materialAcademico.FechaOcurrencia = (DateTime?)fechaOcurrencia;
            materialAcademico.FechaRevisionActualizacion = (DateTime?)fechaRevisionActualizacion;
            materialAcademico.FechaUltimaModificacion = DateTime.Now;
            materialAcademico.FechaVto = (DateTime?)fechaVto;
            materialAcademico.IdCantidadEmpleados = (idCantidadEmpleados == null || idCantidadEmpleados.ToString() == ControlManager.ComboValorExtra) ? null : (int?)Convert.ToInt32(idCantidadEmpleados.ToString());
            materialAcademico.IdCiudad = (idCiudad == null || idCiudad.ToString() == ControlManager.ComboValorExtra) ? null : (int?)Convert.ToInt32(idCiudad.ToString());
            materialAcademico.IdFacturacionAnual = (idFacturacionAnual == null || idFacturacionAnual.ToString() == ControlManager.ComboValorExtra) ? null : (int?)Convert.ToInt32(idFacturacionAnual.ToString());
            materialAcademico.IdFuenteContexto = (idFuenteContexto == null || idFuenteContexto.ToString() == ControlManager.ComboValorExtra) ? null : (int?)Convert.ToInt32(idFuenteContexto.ToString());
            materialAcademico.IdIdioma = Convert.ToInt32(idIdioma.ToString());
            materialAcademico.IdIndustria = (idIndustria == null || idIndustria.ToString() == ControlManager.ComboValorExtra) ? null : (int?)Convert.ToInt32(idIndustria.ToString());
            materialAcademico.IdOrigen = Convert.ToInt32(idOrigen.ToString());
            materialAcademico.IdPais = (idPais == null || idPais.ToString() == ControlManager.ComboValorExtra) ? null : (int?)Convert.ToInt32(idPais.ToString());
            materialAcademico.IdPersonaCreacion = Convert.ToInt32(idPersonaCreacion.ToString());
            materialAcademico.IdPersonaUltimaModificacion = (new PersonaManager()).GetByUsuarioNT((new SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name)).Id;
            materialAcademico.IdRegion = (idRegion == null || idRegion.ToString() == ControlManager.ComboValorExtra) ? null : (int?)Convert.ToInt32(idRegion.ToString());
            materialAcademico.IdTipoMaterial = Convert.ToInt32(idTipoMaterial.ToString());
            materialAcademico.IdTipoTituloAplicacion = (idTipoTituloAplicacion == null || idTipoTituloAplicacion.ToString() == ControlManager.ComboValorExtra) ? null : (int?)Convert.ToInt32(idTipoTituloAplicacion.ToString());
            materialAcademico.ISBN = (isbn == null) ? null : isbn.ToString();
            materialAcademico.LinkRelacionado = (linkRelacionado == null) ? null : linkRelacionado.ToString();
            materialAcademico.MaterialProvisorio = (bool)materialProvisorio;
            materialAcademico.NroPaginas = (nroPaginas == null || nroPaginas.ToString() == string.Empty) ? null : (int?)Convert.ToInt32(nroPaginas.ToString());
            materialAcademico.NumeroMaterial = Convert.ToInt32(numeroMaterial.ToString());
            materialAcademico.Observaciones = (observaciones == null) ? null : observaciones.ToString();
            if (paginaDesde != null && paginaDesde != string.Empty)
                materialAcademico.PaginaDesde = Convert.ToInt32(paginaDesde.ToString());
            if (paginaHasta != null && paginaHasta != string.Empty)
                materialAcademico.PaginaHasta = Convert.ToInt32(paginaHasta.ToString());
            materialAcademico.ResguardoObra = (resguardoObra == null || resguardoObra.ToString() == ControlManager.ComboValorExtra) ? null : (bool?)Convert.ToBoolean(resguardoObra);
            materialAcademico.ResguardoTitulo = (resguardoTitulo == null || resguardoTitulo.ToString() == ControlManager.ComboValorExtra) ? null : (bool?)Convert.ToBoolean(resguardoTitulo);
            materialAcademico.TiempoProcesoPublicacion = Convert.ToInt32(tiempoProcesoPublicacion.ToString());
            materialAcademico.TieneConvenio = (bool?)tieneConvenio;
            materialAcademico.Titulo = titulo.ToString();
            materialAcademico.Version = Convert.ToInt32(version.ToString());
            materialAcademico.RegeneraDoc = (bool)regeneraDoc;
            materialAcademico.URL = url.ToString();
            materialAcademico.IsNovedad = (bool)chkNovedad;
            materialAcademico.IsDestacado = (bool)chkDestacado;
            materialAcademico.ExcluirNovedad = (bool)chkExcluyeNovedad;
            materialAcademico.Comercializable = (bool?)chkComercializable;

            return materialAcademico;
        }

        /// <summary>
        /// Valido los campos requeridos
        /// </summary>
        /// <param name="materialAcademico"></param>
        /// <param name="abstact"></param>
        /// <param name="activo"></param>
        /// <param name="alfabetizacion"></param>
        /// <param name="autorizacionEmpresaPI"></param>
        /// <param name="autorizacionEmpresaProfesor"></param>
        /// <param name="autorizacionUsoPI"></param>
        /// <param name="autorizacionUsoProf"></param>
        /// <param name="catalogacion"></param>
        /// <param name="codigo"></param>
        /// <param name="documentoFileName"></param>
        /// <param name="documentoPdfFileName"></param>
        /// <param name="empresaProtagonista"></param>
        /// <param name="fechaCatCopyRight"></param>
        /// <param name="fechaEscritura"></param>
        /// <param name="fechaImpresionACES"></param>
        /// <param name="fechaOcurrencia"></param>
        /// <param name="fechaRevisionActualizacion"></param>
        /// <param name="fechaVto"></param>
        /// <param name="idCantidadEmpleados"></param>
        /// <param name="idCiudad"></param>
        /// <param name="idFacturacionAnual"></param>
        /// <param name="idFuenteContexto"></param>
        /// <param name="idIdioma"></param>
        /// <param name="idIndustria"></param>
        /// <param name="idOrigen"></param>
        /// <param name="idPais"></param>
        /// <param name="idPersonaCreacion"></param>
        /// <param name="idPersonaUltimaModificacion"></param>
        /// <param name="idRegion"></param>
        /// <param name="idTipoMaterial"></param>
        /// <param name="idTipoTituloAplicacion"></param>
        /// <param name="isbn"></param>
        /// <param name="linkRelacionado"></param>
        /// <param name="materialProvisorio"></param>
        /// <param name="nroPaginas"></param>
        /// <param name="numeroMaterial"></param>
        /// <param name="observaciones"></param>
        /// <param name="paginaDesde"></param>
        /// <param name="paginaHasta"></param>
        /// <param name="resguardoObra"></param>
        /// <param name="resguardoTitulo"></param>
        /// <param name="tiempoProcesoPublicacion"></param>
        /// <param name="tieneConvenio"></param>
        /// <param name="titulo"></param>
        /// <param name="version"></param>
        void ValidarCamposObligatorios(MaterialAcademico materialAcademico, object abstact, object activo, object alfabetizacion, object autorizacionEmpresaPI, object autorizacionEmpresaProfesor,
                                object autorizacionUsoPI, object autorizacionUsoProf, object catalogacion, object codigo, object documentoFileName, object documentoPdfFileName,
                                object empresaProtagonista, object fechaCatCopyRight, object fechaEscritura, object fechaImpresionACES,
                                object fechaOcurrencia, object fechaRevisionActualizacion, object fechaVto, object idCantidadEmpleados, object idCiudad,
                                object idFacturacionAnual, object idFuenteContexto, object idIdioma, object idIndustria, object idOrigen, object idPais, object idPersonaCreacion,
                                object idRegion, object idTipoMaterial, object idTipoTituloAplicacion, object isbn, object linkRelacionado,
                                object materialProvisorio, object nroPaginas, object numeroMaterial, object observaciones, object paginaDesde, object paginaHasta, object resguardoObra,
                                object resguardoTitulo, object tiempoProcesoPublicacion, object tieneConvenio, object titulo, object version, object regeneraDoc, object url)
        {
            try
            {
                String campos = String.Empty;
                if (IsOrigenIae(idOrigen))
                {
                    if (Session["owner"] != null && (bool)Session["owner"] && idTipoMaterial.ToString() != "14")
                    {
                        if (string.IsNullOrEmpty((string)abstact))
                            campos += "Abstract, ";
                        if (materialAcademico.PalabrasClaves == null || materialAcademico.PalabrasClaves.Count == 0)
                            campos += "Palabras Claves, ";
                    }
                    if (idRegion == null || idRegion.ToString() == ControlManager.ComboValorExtra)
                        campos += "Región, ";
                    if (activo == null)
                        campos += "Activo, ";
                    if (alfabetizacion == null || alfabetizacion.ToString() == string.Empty)
                        campos += "Alfabetización, ";
                    if (idIdioma == null || idIdioma.ToString() == ControlManager.ComboValorExtra)
                        campos += "Idioma, ";
                    if (idTipoMaterial == null || idTipoMaterial.ToString() == ControlManager.ComboValorExtra)
                        campos += "Tipo Material, ";
                    if (materialProvisorio == null || materialProvisorio.ToString() == string.Empty)
                        campos += "Provisorio, ";
                    if (numeroMaterial == null || numeroMaterial.ToString() == string.Empty)
                        campos += "Número Material, ";
                    if (tiempoProcesoPublicacion == null || tiempoProcesoPublicacion.ToString() == string.Empty)
                        campos += "Proceso Publicación, ";
                    if (version == null || version.ToString() == string.Empty)
                        campos += "Versión, ";
                    if (materialAcademico.AreasAcademicas == null || materialAcademico.AreasAcademicas.Count == 0)
                        campos += "Areas Académicas, ";
                }

                if (idOrigen == null || idOrigen.ToString() == string.Empty || idOrigen.ToString() == "0")
                    campos += "Origen, ";
                if (titulo == null || titulo.ToString() == string.Empty)
                    campos += "Título, ";
                if (codigo == null || codigo.ToString() == string.Empty)
                    campos += "Código, ";
                if ((nroPaginas == null || nroPaginas.ToString() == String.Empty) && idTipoMaterial.ToString() != "12")
                    campos += "Número de páginas, ";

                if (idPersonaCreacion == null || idPersonaCreacion.ToString() == ControlManager.ComboValorExtra)
                    throw new BusinessException("La persona que esta dando de alta el material no esta registrado en la lista de personas.");

                if (campos.Length > 0)
                {
                    campos = campos.Remove(campos.Length - 2);
                    throw new BusinessException(CAMPOS_OBLIGATORIOS + ": " + campos);
                }
            }
            catch (BusinessException ex)
            {
                ex.Data.Add("UserMessage", ex.Message);
                throw ex;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void ValidarIESE(MaterialAcademico materialAcademico)
        {
            if (materialAcademico.IdOrigen == 80 && (materialAcademico.IdTipoMaterial == 4 || materialAcademico.IdTipoMaterial == 3))
            {
                throw new Exception("No se puede adjuntar documentos en caso o nota tecnica del IESE.");
            }
        }
        public static void SetearDocumento(MaterialAcademico materialAcademico, FileUpload fileUpload)
        {
            try
            {
                if (fileUpload.HasFile)
                {
                    if (!MaterialAcademicoValidationLogic.TipoContenidoEsValido(fileUpload.PostedFile.ContentType))
                        throw new BusinessException("El tipo de archivo seleccionado no está permitido.");

                    materialAcademico.Documento = fileUpload.FileBytes;
                    materialAcademico.DocumentoNombre = fileUpload.FileName;
                    materialAcademico.DocumentoTamano = fileUpload.PostedFile.ContentLength;
                    materialAcademico.Id_Persona_Upload = (new PersonaManager()).GetByUsuarioNT((new BusinessLogic.Security.SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name)).Id;
                    materialAcademico.DocumentoFechaUpload = DateTime.Now;
                    materialAcademico.DocumentoExtension = fileUpload.PostedFile.ContentType;
                }
            }
            catch (BusinessException ex)
            {
                ex.Data.Add("UserMessage", ex.Message);
                throw ex;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Valido si el usuario modifico el documento
        /// </summary>
        /// <param name="materialAcademico"></param>
        public bool ValidarUploadDocumento(MaterialAcademico materialAcademico)
        {
            return (new MaterialAcademicoManager()).DocumentoComparer(materialAcademico.Documento, materialAcademico.DocumentoPersistente, materialAcademico.DocumentoPDF);
        }

        public static void ValidarResumen(object resumen, object titulo, object idOrigen)
        {
            try
            {
                String res = resumen.ToString();
                if (!String.IsNullOrEmpty(res))
                {
                    if (res.Equals(titulo.ToString()))
                        throw new BusinessException("El campo Abstract debe ser distinto al Título.");

                    if (res.Length < int.Parse(WebConfigEntity.GetValueByKay(KEYs.TXTABSTRACT_MINLENGTH)) && (new OrigenManejador()).IsOrigenIAE(int.Parse(idOrigen.ToString())))
                        throw new BusinessException(string.Format("El campo Abstract debe tener una longitud mayor a {0}.", WebConfigEntity.GetValueByKay(KEYs.TXTABSTRACT_MINLENGTH)));
                }
                else
                {
                    if ((new OrigenManejador()).IsOrigenIAE(int.Parse(idOrigen.ToString())))
                        throw new BusinessException(string.Format("El campo Abstract no puede estar vacío y debe tener una longitud mayor a {0}.", WebConfigEntity.GetValueByKay(KEYs.TXTABSTRACT_MINLENGTH)));
                }
            }
            catch (BusinessException ex)
            {
                ex.Data.Add("UserMessage", ex.Message);
                throw ex;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void ValidarAutorias(MaterialAcademico MaterialAcademicoOwner, object idOrigen)
        {
            try
            {
                var result = MaterialAcademicoOwner.Autorias.Where(a => a.Mencion.ToLower() == "autor");

                if (!result.Any() && (new OrigenManejador()).IsOrigenIAE(int.Parse(idOrigen.ToString()))) // Javier O. Chércoles - 14/03/2013 11:13 a.m. - Valido que el autor exista si el origen es IAE.
                    throw new BusinessException("Debe existir al menos un autor en la solapa Autorías.");
            }
            catch (BusinessException ex)
            {
                ex.Data.Add("UserMessage", ex.Message);
                throw ex;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void SetearAutorizacionEmpresa(DropDownList ddlAutorizacionEmpresaProf, DropDownList ddlAutorizacionEmpresaPI, DropDownList ddlFuenteContexto)
        {
            int? indice = MaterialAcademicoValidationLogic.ObtenerIndiceFuenteContextoAutorizEmp(ddlFuenteContexto.SelectedValue);
            if (indice != null)
            {
                ddlAutorizacionEmpresaProf.SelectedValue = ControlManager.ComboValorExtra;
                ddlAutorizacionEmpresaPI.SelectedValue = ControlManager.ComboValorExtra;
            }
            else
            {
                ddlAutorizacionEmpresaProf.SelectedValue = "False";
                ddlAutorizacionEmpresaPI.SelectedValue = "False";
            }
        }

        public static void SetearFechaImpresionACES(Telerik.Web.UI.RadDatePicker rdpFechaEscritura, Telerik.Web.UI.RadDatePicker rdpFechaImpresionACES)
        {
            rdpFechaImpresionACES.SelectedDate = rdpFechaEscritura.SelectedDate;
        }

        public static void PuedeActivarMaterial(MaterialAcademico MaterialAcademicoOwner, object activo)
        {
            try
            {
                if (MaterialAcademicoOwner.IsVersionAnterior)
                    if (activo != null && (bool)activo)
                        throw new BusinessException("No se puede activar una versión anterior del material.");
            }
            catch (BusinessException ex)
            {
                ex.Data.Add("UserMessage", ex.Message);
                throw ex;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void SetearFoto(MaterialAcademico materialAcademico, FileUpload fileUpload)
        {
            try
            {
                if (fileUpload.HasFile)
                {
                    if (!MaterialAcademicoValidationLogic.TipoContenidoFotoEsValido(fileUpload.PostedFile.ContentType))
                        throw new BusinessException("El tipo de archivo seleccionado no está permitido.");
                    if (!MaterialAcademicoValidationLogic.PermiteTamanoFoto(Convert.ToInt32(fileUpload.PostedFile.ContentLength)))
                        throw new BusinessException(String.Format("El tamaño máximo del archivo es de {0} MB", (Convert.ToInt32(WebConfigEntity.GetValueByKay(KEYs.TAMANO_MAX_ARCHIVO_UPLOAD_FOTO)) / 1024) / 1024));

                    materialAcademico.Foto = fileUpload.FileBytes;
                    materialAcademico.FotoExtension = fileUpload.PostedFile.ContentType;
                }
            }
            catch (BusinessException ex)
            {
                ex.Data.Add("UserMessage", ex.Message);
                throw ex;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static void ValidarAlfabetizacion(object alfabetizacion, object titulo)
        {
            try
            {
                if (titulo.ToString().Length < Convert.ToInt32(alfabetizacion.ToString()))
                    throw new BusinessException(String.Format("La alfabetización no puede ser mayor que la longitud del título({0})", titulo.ToString().Length));
            }
            catch (BusinessException ex)
            {
                ex.Data.Add("UserMessage", ex.Message);
                throw ex;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void AplicarSeguridadEdicion(List<object> controles, MaterialAcademico materialAcademico)
        {
            if (!materialAcademico.Activo)
            {
                foreach (object o in controles)
                {
                    if (((System.Web.UI.WebControls.WebControl)o).ID.EndsWith("btnCancelar"))
                        ((System.Web.UI.WebControls.Button)o).Text = "Volver";
                    else
                        ((System.Web.UI.WebControls.WebControl)o).Visible = false;

                }
                return;
            }

            if (UserIsOwner())//SI ES OWNER POR FUNCION
                return;

            switch (((EnumEstadosDeProcesos.Estados)materialAcademico.IdEstado))
            {

                case EnumEstadosDeProcesos.Estados.Verificar:
                case EnumEstadosDeProcesos.Estados.Registrar:
                case EnumEstadosDeProcesos.Estados.Publicado_Interior:
                case EnumEstadosDeProcesos.Estados.Publicado:
                    if (materialAcademico.Id > 0)
                    {
                        foreach (object o in controles)
                        {
                            if (((System.Web.UI.WebControls.WebControl)o).ID.EndsWith("btnCancelar"))
                                ((System.Web.UI.WebControls.Button)o).Text = "Volver";
                            else
                                ((System.Web.UI.WebControls.WebControl)o).Visible = false;
                        }
                    }
                    break;

                default:
                    if (!ActivarFuncionByName("editarMaterial"))
                    {
                        foreach (object o in controles)
                        {
                            if (((System.Web.UI.WebControls.WebControl)o).ID.EndsWith("btnCancelar"))
                                ((System.Web.UI.WebControls.Button)o).Text = "Volver";
                            else
                                ((System.Web.UI.WebControls.WebControl)o).Visible = false;
                        }
                    }
                    else
                    {
                        if (materialAcademico.Id > 0 && !(new MaterialAcademicoManager()).IsOwner(materialAcademico, (new SecurityManager()).GetUserByLogonName(HttpContext.Current.User.Identity.Name)))
                        {
                            foreach (object o in controles)
                            {
                                if (((System.Web.UI.WebControls.WebControl)o).ID.EndsWith("btnCancelar"))
                                    ((System.Web.UI.WebControls.Button)o).Text = "Volver";
                                else
                                    ((System.Web.UI.WebControls.WebControl)o).Visible = false;

                            }
                        }
                    }
                    break;
            }
        }


    }
}
