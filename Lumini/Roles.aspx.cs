using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml.Linq;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.BusinessLogic.Log;

namespace Lumini
{
    public partial class Roles : PaginaAbstracta
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            btnFiltro.Click += new ImageClickEventHandler(btnFiltro_Click);
            grdRoles.RowEditing += new GridViewEditEventHandler(grdRoles_RowEditing);
            grdRoles.RowDeleting += new GridViewDeleteEventHandler(grdRoles_RowDeleting);
            btnNuevo.Click += new ImageClickEventHandler(btnNuevo_Click);

            if (!IsPostBack)
            {
                LoadSecurity(HttpContext.Current.User.Identity.Name);
                PermitirAlta(btnNuevo);
                CargarLista();
            }
        }

        void grdRoles_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                HiddenField _Hid = grdRoles.Rows[e.RowIndex].FindControl("hfIf") as HiddenField;
                if (_Hid.Value != null)
                    (new BusinessLogic.RolManager()).Delete(int.Parse(_Hid.Value));

                CargarLista();
            }
            catch (System.Data.SqlClient.SqlException sqlex)
            {
                if (sqlex.Number.Equals(547))
                    MostrarAlerta("Debe quitar las funciones al rol antes de eliminarlo");
                else
                    MostrarAlerta(sqlex.Message);

                BusinessLogic.Log.logManager.LogError(sqlex.Message, Procesos.Baja, Modulos.Roles);
            }
            catch (Exception ex)
            {
                MostrarAlerta(ex.Message);
                BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Baja, Modulos.Roles);
            }
            finally { }
        }

        void btnNuevo_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("/rolesEditar.aspx");
        }

        void grdRoles_RowEditing(object sender, GridViewEditEventArgs e)
        {
            HiddenField _id = grdRoles.Rows[e.NewEditIndex].FindControl("hfIf") as HiddenField;
            Response.Redirect(string.Format("/RolesEditar.aspx?id={0}", _id.Value));
        }

        void btnFiltro_Click(object sender, ImageClickEventArgs e)
        {
            CargarLista();
        }

        void CargarLista()
        {
            try
            {
                grdRoles.DataSource = (new BusinessLogic.RolManager()).GetDataSource(txtNombre.Text);
                grdRoles.DataBind();                
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Consulta, Modulos.Roles);
                MostrarAlerta(ex.Message);
            }
            finally
            { }
        }

        
    }
}
