using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessLogic;
using Lumini.BusinessEntities;
using System.Text;

namespace Lumini
{
    public partial class EditarPrecios : PaginaAbstracta
    {
        int _id
        {
            get { return (Session["id"] == null) ? 0 : (int)Session["id"]; }
            set { Session.Add("id", value); }
        }

        List<TipoMaterial_ListaPrecio> TipoMaterial_listaPreciosOwner
        {
            get { return (Session["lp"] == null) ? (new List<TipoMaterial_ListaPrecio>()) : ((List<TipoMaterial_ListaPrecio>)Session["lp"]); }
            set { Session.Add("lp", value); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            grdTipoUsuario.RowEditing += new GridViewEditEventHandler(grdTipoUsuario_RowEditing);
            grdTipoUsuario.RowCancelingEdit += new GridViewCancelEditEventHandler(grdTipoUsuario_RowCancelingEdit);
            btnAceptar.Click += new EventHandler(btnAceptar_Click);
            btnCancelar.Click += new EventHandler(btnCancelar_Click);
            if (!IsPostBack)
            {
                cargarCombo();
                if (Request.QueryString["id"] != null)
                {
                    TipoMaterial_listaPreciosOwner = (new TipoMaterial_ListaPreciosManager()).List(int.Parse(Request.QueryString["id"].ToString()));
                    cboTipoMaterial.SelectedValue = Request.QueryString["id"];
                }
                cargarGrilla();

            }
        }

        void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("./AdministracionPrecios.aspx");
        }

        void btnAceptar_Click(object sender, EventArgs e)
        {
            if (cboTipoMaterial.SelectedValue.Equals(string.Empty))
            {
                MostrarAlerta("Debe seleccionar un tipo de material.");

            }
            else
            {
                try
                {
                    foreach (TipoMaterial_ListaPrecio entity in TipoMaterial_listaPreciosOwner)
                    {
                        entity.IdTipoMaterial = int.Parse(cboTipoMaterial.SelectedValue);
                        (new TipoMaterial_ListaPreciosManager()).Save(entity);
                    }
                    Response.Redirect("./AdministracionPrecios.aspx");
                }
                catch (Exception ex)
                {
                    BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Lumini.BusinessLogic.Enumeraciones.Procesos.Alta, Lumini.BusinessLogic.Enumeraciones.Modulos.Edicion_Precios_Publishing);
                    MostrarAlerta(ex.Message);
                }
                finally { }
            }
        }

        void grdTipoUsuario_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            grdTipoUsuario.EditIndex = -1;
            cargarGrilla();
        }


        protected void grdTipoUsuario_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            var resul = from t in TipoMaterial_listaPreciosOwner
                        where t.IdTipoUsuario == _id
                        orderby t.IdTipoUsuario
                        select t;

            decimal _valor = (decimal.Parse(((TextBox)grdTipoUsuario.Rows[e.RowIndex].FindControl("txtEditPrecio")).Text));
            resul.ElementAt(0).PrecioUSD = _valor;
            //TipoMaterial_listaPreciosOwner.Add(resul.ElementAt(0));
            grdTipoUsuario.EditIndex = -1;
            DataBind();
            cargarGrilla();
        }

        void grdTipoUsuario_RowEditing(object sender, GridViewEditEventArgs e)
        {
            _id = int.Parse(((HiddenField)grdTipoUsuario.Rows[e.NewEditIndex].FindControl("grdId")).Value);
            string PrecioUSD = ((HiddenField)grdTipoUsuario.Rows[e.NewEditIndex].FindControl("grdUSD")).Value;
            grdTipoUsuario.EditIndex = e.NewEditIndex;
            cargarGrilla();
            TextBox _txtUSD = ((TextBox)grdTipoUsuario.Rows[e.NewEditIndex].FindControl("txtEditPrecio"));
            _txtUSD.Focus();
        }

        void cargarCombo()
        {
            cboTipoMaterial.DataSource = (new TipoMaterialManager()).GetList();
            cboTipoMaterial.DataValueField = "Id";
            cboTipoMaterial.DataTextField = "Descripcion";
            cboTipoMaterial.DataBind();
            cboTipoMaterial.Items.Add((new ListItem(string.Empty, string.Empty)));
            cboTipoMaterial.SelectedValue = string.Empty;
        }

        void cargarGrilla()
        {
            grdTipoUsuario.DataSource = TipoMaterial_listaPreciosOwner;
            grdTipoUsuario.DataBind();
        }
    }
}
