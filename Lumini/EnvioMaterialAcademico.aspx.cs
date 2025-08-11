using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Security;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.BusinessLogic.Log;
using Lumini.PageControllers;
using System.Web.Services;
using Telerik.Web.UI;
using System.IO;

namespace Lumini
{
    public partial class EnvioMaterialAcademico : EnvioMaterialesAcademicosControllers
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            btnImportarUser.Click += new ImageClickEventHandler(btnImportarUser_Click);
            btnAddAdjunto.Click += new ImageClickEventHandler(btnAddAdjunto_Click);
            btnEnviar.Click += new EventHandler(btnEnviar_Click);
            btnAddMaterialAcademico.Attributes.Add("OnClick", string.Format("btnAddMaterialAcademico_click('{0}')", IframeSerchMaterial.ClientID));
            grdMaterialesAcademicos.PageIndexChanging += new GridViewPageEventHandler(grdMaterialesAcademicos_PageIndexChanging);
            grdMaterialesAcademicos.RowCancelingEdit += new GridViewCancelEditEventHandler(grdMaterialesAcademicos_RowCancelingEdit);
            grdMaterialesAcademicos.RowEditing += new GridViewEditEventHandler(grdMaterialesAcademicos_RowEditing);
            grdUsuarios.PageIndexChanging += new GridViewPageEventHandler(grdUsuarios_PageIndexChanging);
            grdAdjuntos.PageIndexChanging += new GridViewPageEventHandler(grdAdjuntos_PageIndexChanging);
            grdAdjuntos.RowEditing += new GridViewEditEventHandler(grdAdjuntos_RowEditing);

            if (!IsPostBack)
            {
                _ClearObject();
                CargarGrillaUsuarios(grdUsuarios);
                CargarGrillaAdjuntos(grdAdjuntos);
            }

            CargarListaMaterialesAcademicos(grdMaterialesAcademicos);
        }

        void grdAdjuntos_RowEditing(object sender, GridViewEditEventArgs e)
        {
            int indice = grdAdjuntos.PageSize * grdAdjuntos.PageIndex + e.NewEditIndex;
            eliminarAdjunto(grdAdjuntos, indice);
        }


        protected void AsyncUpload1_FileUploaded(object sender, FileUploadedEventArgs e)
        {
            _importarAdjunto(grdAdjuntos, e);
        }

        /// <summary>
        /// Persiste los datos ingresados
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void btnEnviar_Click(object sender, EventArgs e)
        {
            try
            {
                if (grdUsuarios.Rows.Count == 0) { MostrarAlerta("Error al Cargar Archivo de Usuarios"); }
                
                else
                {
                    Save(dteFechaExpiracion.SelectedDate.Value, int.Parse(cneCantidadCopias.Text), int.Parse(cneCantidadAperturas.Text));
                    MostrarAlerta("Los datos se cargaron con exito");
                    _ClearObject();
                    CargarGrillaUsuarios(grdUsuarios);
                    CargarGrillaAdjuntos(grdAdjuntos);
                    CargarListaMaterialesAcademicos(grdMaterialesAcademicos);
                    cneCantidadAperturas.Text = "0";
                    cneCantidadCopias.Text = "0";
                }
            }
            catch (Exception ex)
            {
                MostrarAlerta(ex.Message);
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Alta, Modulos.DRM_Manual_Envio_Materiales);
            }
        }

        protected void grdMaterialesAcademicos_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            TextBox _oCantidad = grdMaterialesAcademicos.Rows[e.RowIndex].FindControl("txtEditCantidad") as TextBox;
            HiddenField _oid = grdMaterialesAcademicos.Rows[e.RowIndex].FindControl("maeid") as HiddenField;
            var _ma = from ma in MaterialesSeleccionados
                      where ma.Id == int.Parse(_oid.Value)
                      select ma;
            _ma.ElementAt(0).Cantidad = int.Parse(_oCantidad.Text);
            grdMaterialesAcademicos.EditIndex = -1;
            grdMaterialesAcademicos.DataBind();
            CargarListaMaterialesAcademicos(grdMaterialesAcademicos);
        }

        void grdMaterialesAcademicos_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            grdMaterialesAcademicos.EditIndex = -1;
            CargarListaMaterialesAcademicos(grdMaterialesAcademicos);
        }

        void grdMaterialesAcademicos_RowEditing(object sender, GridViewEditEventArgs e)
        {
            HiddenField _oid = grdMaterialesAcademicos.Rows[e.NewEditIndex].FindControl("maid") as HiddenField;
            if (_oid.Value.Equals(string.Empty))
            {
                grdMaterialesAcademicos.EditIndex = -1;
                CargarListaMaterialesAcademicos(grdMaterialesAcademicos);
                return;
            }
            var _ma = from ma in MaterialesSeleccionados
                      where ma.Id == int.Parse(_oid.Value)
                      select ma;

            grdMaterialesAcademicos.EditIndex = e.NewEditIndex;
            CargarListaMaterialesAcademicos(grdMaterialesAcademicos);
            TextBox _oCantidad = grdMaterialesAcademicos.Rows[e.NewEditIndex].FindControl("txtEditCantidad") as TextBox;
            _oCantidad.Text = _ma.ElementAt(0).Cantidad.ToString();
            _oCantidad.Focus();
        }

        void grdMaterialesAcademicos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdMaterialesAcademicos.PageIndex = e.NewPageIndex;
            CargarListaMaterialesAcademicos(grdMaterialesAcademicos);
        }


        [WebMethod]
        public static void ImportarMA()
        {
            try
            {
                _ImportarMaterialAcademicoSeleccionados();
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        /// <summary>
        /// Controla el evento PageIndexChanginig
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void grdAdjuntos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdAdjuntos.PageIndex = e.NewPageIndex;
            CargarGrillaAdjuntos(grdAdjuntos);
        }

        /// <summary>
        /// Controla el evento PageIndexChanging
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void grdUsuarios_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdUsuarios.PageIndex = e.NewPageIndex;
            CargarGrillaUsuarios(grdUsuarios);
        }

        /// <summary>
        /// Agrega el documento adjunto
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void btnAddAdjunto_Click(object sender, ImageClickEventArgs e)
        {
            /*
            try
            {
                //_importarAdjunto(grdAdjuntos);
                foreach (UploadedFile f in AsyncUpload1.UploadedFiles)
                {
                    f.SaveAs("c:\\temp\\" + f.GetName(), true);
                }

            }
            catch (Exception ex)
            {
                MostrarAlerta(ex.Message);
            }*/
        }

        /// <summary>
        /// Importa los usuarios desde el archivo de excel
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void btnImportarUser_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                _ImportarUsuarios(grdUsuarios, fuUsuarios);
            }
            catch (Exception ex)
            {
                MostrarAlerta(ex.Message);
            }
        }


    }
}