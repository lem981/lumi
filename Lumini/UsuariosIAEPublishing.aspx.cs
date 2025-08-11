using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessLogic;
using Lumini.BusinessEntities;

namespace Lumini
{
    public partial class UsuariosIAEPublishing : PageControllers.UsuarioIAEPUblishingControllers
    {
        private DataTable dtDataSource
        {
            get { return (Session["datasource"]==null)? (new DataTable()):(DataTable)Session["datasource"]; }
            set { Session.Add("datasource", value); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            btnEditar_Grabar.Click += new ImageClickEventHandler(btnEditar_Grabar_Click);
            btnAdminPass_Grabar.Click += new ImageClickEventHandler(btnAdminPass_Grabar_Click);
            btnFiltrar.Click += new ImageClickEventHandler(btnFiltrar_Click);
            grdUsuarios.RowUpdating += new GridViewUpdateEventHandler(grdUsuarios_RowUpdating);
            grdUsuarios.SelectedIndexChanging += new GridViewSelectEventHandler(grdUsuarios_SelectedIndexChanging);
            grdUsuarios.PageIndexChanging += new GridViewPageEventHandler(grdUsuarios_PageIndexChanging);
            if (!IsPostBack)
            {
                CargarCombos();
                CargarGrilla();
            }
            DataSet _ds = (new UsuarioIAEPublishingManager()).GetFiltrosIntellisense();
            ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), LlenarFiltroNombre(txtNombresTags.ClientID, _ds), true);
            ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), LlenarFiltroNombre(txtApellidoTags.ClientID, _ds), true);
            ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), LlenarFiltroNombre(txtEmailTags.ClientID, _ds), true);              
        }

        void grdUsuarios_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdUsuarios.PageIndex = e.NewPageIndex;
            CargarGrilla();
        }


        void btnAdminPass_Grabar_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                UsuarioIAEPublishing _entity = (new UsuarioIAEPublishingManager()).Get(int.Parse(hAdminPassId.Value));
                _entity.UsuarioActivo = chkApActivo.Checked;
                _entity.UsuarioBloqueado = chkApBloqueado.Checked;
                (new UsuarioIAEPublishingManager()).Update(_entity);
                if (!txtApPasword.Text.Equals(string.Empty))
                    (new UsuarioIAEPublishingManager()).PasswordUpdate(_entity, txtApPasword.Text);

                mpAdminPassword.Hide();
                lblApApellido.Text = string.Empty;
                lblApmail.Text = string.Empty;
                lblApNombre.Text = string.Empty;
                txtApPasword.Text = string.Empty;
                txtApConfirmarPassword.Text = string.Empty;
                CargarGrilla();
            }
            catch (Exception ex)
            {
                MostrarAlerta(ex.Message);
            }
            finally { }
        }

        void btnEditar_Grabar_Click(object sender, ImageClickEventArgs e)
        {
            BusinessEntities.UsuarioIAEPublishing _uEntity = (new UsuarioIAEPublishingManager()).Get(int.Parse(hieditarID.Value.ToString()));

            _uEntity.UsuarioNombre = txtNombre.Text;
            _uEntity.UsuarioApellido = txtApellido.Text;
            _uEntity.UsuarioEmail = txtMail.Text;
            _uEntity.AprobadoPorPublishing = chkEditarAprobado.Checked;
            _uEntity.PagoDiferido = chkEditarPagoDiferido.Checked;
            _uEntity.ExcentoDoNotCopy = chkEditarExcentoDoNotCopy.Checked;
            _uEntity.IdTipoUsuario = int.Parse(cboEditarTipoUsuario.SelectedValue);

            (new UsuarioIAEPublishingManager()).Update(_uEntity);
            mpEditarUsuarioP.Hide();

            CargarGrilla();

            txtNombre.Text = string.Empty;
            txtApellido.Text = string.Empty;
            txtMail.Text = string.Empty;
            chkEditarAprobado.Checked = false;
            chkEditarPagoDiferido.Checked = false;
            chkEditarExcentoDoNotCopy.Checked = false;

        }

        void grdUsuarios_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            hAdminPassId.Value = ((HiddenField)grdUsuarios.Rows[e.RowIndex].FindControl("hdId")).Value;
            string _filter = (string.Format("Usuario_id = {0}", hAdminPassId.Value));
            string _password = (new UsuarioIAEPublishingManager()).Get(int.Parse(hAdminPassId.Value)).UsuarioPassword;
            foreach (DataRow _dr in dtDataSource.Select(_filter))
            {
                lblApNombre.Text = _dr["Nombre"].ToString();
                lblApApellido.Text = _dr["Apellido"].ToString();
                lblApmail.Text = _dr["Mail"].ToString();
                txtApPasword.Text = _password;
                txtApConfirmarPassword.Text = _password;
                chkApBloqueado.Checked = (bool)_dr["isBloqueado"];
                chkApActivo.Checked = (bool)_dr["isActivo"];
            }
            mpAdminPassword.Show();
        }

        void grdUsuarios_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            hieditarID.Value = ((HiddenField)grdUsuarios.Rows[e.NewSelectedIndex].FindControl("hdId")).Value; 
            string _filter = (string.Format("Usuario_id = {0}",hieditarID.Value));

            foreach (DataRow _dr in dtDataSource.Select(_filter))
            {
                txtNombre.Text = _dr["Nombre"].ToString();
                txtApellido.Text= _dr["Apellido"].ToString();
                txtMail.Text = _dr["Mail"].ToString();
                chkEditarExcentoDoNotCopy.Checked = (bool)_dr["isExcento"];
                chkEditarPagoDiferido.Checked = (bool)_dr["isPagoDiferido"];
                chkEditarAprobado.Checked = (bool)_dr["isAprobado"];
                cboEditarTipoUsuario.SelectedValue = _dr["idTipoUsuario"].ToString();

            }
            mpEditarUsuarioP.Show();
        }   

        void btnFiltrar_Click(object sender, ImageClickEventArgs e)
        {
            CargarGrilla();
        }

        void CargarCombos()
        {
            cboTipoUsuario.DataSource = (new TipoUsuarioManager()).GetDataSet();
            cboTipoUsuario.DataTextField = "Descripcion";
            cboTipoUsuario.DataValueField = "Id";
            cboTipoUsuario.DataBind();
            cboTipoUsuario.Items.Add((new ListItem("Todos", "0")));
            cboTipoUsuario.SelectedValue = "0";

            cboEditarTipoUsuario.DataSource = cboTipoUsuario.DataSource;
            cboEditarTipoUsuario.DataTextField = "Descripcion";
            cboEditarTipoUsuario.DataValueField = "Id";
            cboEditarTipoUsuario.DataBind();

        }

        void CargarGrilla()
        {
            dtDataSource = (new UsuarioIAEPublishingManager()).GetUsuarioDs(txtNombresTags.Value, txtApellidoTags.Value, txtEmailTags.Value, int.Parse(cboActivo.SelectedValue), int.Parse(cboBloqueado.SelectedValue), int.Parse(cboAprobado.SelectedValue), int.Parse(cboPagoDiferido.SelectedValue), int.Parse(cboTipoUsuario.SelectedValue)).Tables[0];
            grdUsuarios.DataSource = dtDataSource;
            grdUsuarios.DataBind();
        }



    }
}
