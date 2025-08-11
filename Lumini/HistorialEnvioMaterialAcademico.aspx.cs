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

namespace Lumini
{
    public partial class HistorialEnvioMaterialAcademico : PaginaAbstracta
    {

        private DataTable _dtSource
        {
            get { return (DataTable)Session["dtSource"]; }
        }

        private bool _isManual
        {
            get { return (Request.QueryString["isManual"].Equals("1")) ? true : false; }
        }

        #region Eventos

        protected void Page_Load(object sender, EventArgs e)
        {
            IniEventos();
            LoadSecurity(HttpContext.Current.User.Identity.Name);
            if (!IsPostBack)
            {
                Session.Add("dtSource", (new NotificacionesManager()).GetNotificacionesEnvio(_isManual, string.Empty,string.Empty,string.Empty).Tables[0]);
                LlenarGrillaEnvios();
            }

        }

        void btnLimpiar_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                LimpiarFiltro();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Envio, Modulos.MaterialesAcademicos);
                MostrarAlerta(ex.Message);
            }
        }

        void btnFiltrar_Click(object sender, ImageClickEventArgs e)
        {
            string _fecha = (dteFechaEnvio.SelectedDate == null) ? string.Empty : dteFechaEnvio.SelectedDate.Value.ToString();
            Session.Remove("dtSource");
            Session.Add("dtSource", (new NotificacionesManager()).GetNotificacionesEnvio(_isManual, txtUsuario.Text, _fecha, txtTitulo.Text).Tables[0]);
            LlenarGrillaEnvios();
        }


        #endregion Eventos

        void IniEventos() {
            btnFiltrar.Click += new ImageClickEventHandler(btnFiltrar_Click);
            btnLimpiar.Click += new ImageClickEventHandler(btnLimpiar_Click);
            btnGrabar.Click += new ImageClickEventHandler(btnGrabar_Click);
            grdEnvios.PageIndexChanging += new GridViewPageEventHandler(grdEnvios_PageIndexChanging);
            grdEnvios.RowEditing += new GridViewEditEventHandler(grdEnvios_RowEditing);
            grdEnvios.RowCancelingEdit += new GridViewCancelEditEventHandler(grdEnvios_RowCancelingEdit);            
        }

        void btnGrabar_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                foreach (DataRow _row in _dtSource.Rows)
                {
                    Notificaciones _entity = (new NotificacionesManager()).Get(int.Parse(_row["id"].ToString()));
                    if (_entity.Enviado != (bool)_row["Enviado"])
                    {
                        _entity.Enviado = (bool)_row["Enviado"];
                        (new NotificacionesManager()).Update(_entity, _entity.Enviado);
                    }
                }

                LimpiarFiltro();
            }
            catch (Exception ex)
            {
                MostrarAlerta(ex.Message);
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Modificacion, Modulos.Notificaciones);
            }
        }

        protected void grdEnvios_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            string _id = ((HiddenField)grdEnvios.Rows[e.RowIndex].FindControl("grdId")).Value;
            DataRow[] dr = _dtSource.Select(string.Format("id={0}", _id));
            if (dr.Length > 0)
                dr[0]["Enviado"] = false;

            grdEnvios.EditIndex = -1;
            LlenarGrillaEnvios();
        }

        void grdEnvios_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            grdEnvios.EditIndex = -1;
            LlenarGrillaEnvios();
        }

        void grdEnvios_RowEditing(object sender, GridViewEditEventArgs e)
        {
            grdEnvios.EditIndex = e.NewEditIndex;
            LlenarGrillaEnvios();
        }

        void grdEnvios_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdEnvios.PageIndex = e.NewPageIndex;
            LlenarGrillaEnvios();
        }

        void LlenarGrillaEnvios()
        {
            grdEnvios.DataSource = _dtSource ;
            grdEnvios.DataBind();
        }

        void LimpiarFiltro() {
            dteFechaEnvio.SelectedDate = null;
            txtUsuario.Text = string.Empty;
            txtTitulo.Text = string.Empty;
            Session.Remove("dtSource");             
            Session.Add("dtSource", (new NotificacionesManager()).GetNotificacionesEnvio(_isManual, string.Empty, string.Empty, string.Empty).Tables[0]);
            LlenarGrillaEnvios();
        }

    }
}
