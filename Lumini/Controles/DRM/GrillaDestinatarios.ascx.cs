using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessEntities.EnviosDRM;
using Lumini.BusinessLogic.EnviosDRM;
using Lumini.BusinessLogic;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic.Envios;

namespace Lumini.Controles.DRM
{
    public partial class GrillaDestinatarios : System.Web.UI.UserControl
    {
        private ManagerEnviosMock _CRMMock = new ManagerEnviosMock();
        private DestinatarioDRMManager _destinatarioManager = new DestinatarioDRMManager();
        private ImportadorExcelManager _excelManager = new ImportadorExcelManager();
        private UsuarioDRMManager _usuarioManager = new UsuarioDRMManager();
        private CrmManager _crmManager = new CrmManager();

        public List<DestinatarioDRM> Destinatarios
        {
            get { return (Session["destinatariosseleccionados"] != null) ? ((List<DestinatarioDRM>)Session["destinatariosseleccionados"]) : (new List<DestinatarioDRM>()); }
            set { Session.Add("destinatariosseleccionados", value); }
        }
     
        public void GrillaAgregadosBind()
        {
            this.TipoDocumento  = new TipoDocumentoManager().GetList();
            var destinatarios   = DestinatariosAgregadosOrdenados();
            Destinatarios       = DestinatariosAgregadosOrdenados();

            if (!IsEnvioDRMPublishing)
            {
                if (destinatarios.Count() <= 0)
                    destinatarios.Add(new DestinatarioDRM());

                gridDestinatariosAgregados.DataSource = destinatarios;
                gridDestinatariosAgregados.DataBind();
            }
            else 
            {
                gridDestinatariosAgregadosPublishing.DataSource = destinatarios;
                gridDestinatariosAgregadosPublishing.DataBind();
            }
        }

        public void FillGrillaAgregadosBind()
        {
            Destinatarios.Add(new DestinatarioDRM());

            gridDestinatariosAgregados.DataSource = Destinatarios;
            gridDestinatariosAgregados.DataBind();
        }

        public EnvioDRM MainDataSource
        {
            get
            {
                if (Session["mainDataSource"] == null)
                {
                    Session["mainDataSource"] = new EnvioDRM();
                }
                return Session["mainDataSource"] as EnvioDRM;
            }
            set
            {
                Session["mainDataSource"] = value;
            }
        }

        public List<DestinatarioDRM> DestinatariosAgregados {
            get
            {
                if (Session["gridAgregar"] == null)
                {
                    Session["gridAgregar"] = new List<DestinatarioDRM>();
                }
                return Session["gridAgregar"] as List<DestinatarioDRM>;
            }
            set
            {
                Session["gridAgregar"] = value;
            }
        }

        public List<TipoDocumento> TipoDocumento
        {
            get
            {
                if (Session["gridTipoDocumento"] == null)
                {
                    Session["gridTipoDocumento"] = new List<TipoDocumento>();
                }
                return Session["gridTipoDocumento"] as List<TipoDocumento>;
            }
            set
            {
                Session["gridTipoDocumento"] = value;
            }
        }


        public string ExcelPath {
            get {
                if (Session["ExcelPath"] == null)
                {
                    Session["ExcelPath"] =string.Empty;
                }
                return Session["ExcelPath"] as string;
            }
            set 
            { 
                Session["ExcelPath"] = value; 
            }
        }

        public bool HabilitarMateriales
        {
            get
            {
                if (Session["HabilitarMateriales"] == null)
                {
                    Session["HabilitarMateriales"] = false;
                }
                return Convert.ToBoolean(Session["HabilitarMateriales"]);
            }
            set
            {
                Session["HabilitarMateriales"] = value;
            }
        }

        public bool IsEnvioDRMPublishing
        {
            get
            {
                if (Session["IsEnvioDRMPublishing"] == null)
                {
                    Session["IsEnvioDRMPublishing"] = false;
                }
                return Convert.ToBoolean(Session["IsEnvioDRMPublishing"]);
            }
            set
            {
                Session["IsEnvioDRMPublishing"] = value;
            }
        }

        protected bool EdicionHabilitada()
        {
            return HabilitarMateriales || IsEnvioDRMPublishing;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            btnAgregar.Enabled                              = HabilitarMateriales;
            btnEliminarAgregados.Enabled                    = HabilitarMateriales;
            gridDestinatariosAgregados.Visible              = !IsEnvioDRMPublishing;
            gridDestinatariosAgregadosPublishing.Visible    = IsEnvioDRMPublishing;
            uploadDestinatarios.Visible                     = !IsEnvioDRMPublishing;

            if (!IsPostBack) {

                this.ExcelPath = null;
                this.DestinatariosAgregados = new List<DestinatarioDRM>();
                this.GrillaAgregadosBind();
            }
        }


        public delegate void AgregarButtonClicked();
        public event AgregarButtonClicked OnAgregarButtonClicked;
        protected void btnAgregar_Click(object sender, EventArgs e)
        {

            if (OnAgregarButtonClicked != null)
            {
                OnAgregarButtonClicked();
            }
           
        }

        protected void fileUpload_Complete(object sender, EventArgs e) 
        {
            var ext = System.IO.Path.GetExtension(fileUploadExcel.FileName);
            var fname = System.IO.Path.GetFileNameWithoutExtension(fileUploadExcel.FileName);
            var fileToSave = fname + "_" + Guid.NewGuid() + ext;
            this.ExcelPath = System.Web.Configuration.WebConfigurationManager.AppSettings["TEMP_PATH"].ToString() + fileToSave;
            fileUploadExcel.PostedFile.SaveAs(this.ExcelPath);
        }

        protected void btnEliminarAgregados_Click(object sender, EventArgs e)
        {
            
            this.MainDataSource.Destinatarios.RemoveAll(d => d.Guardado.Equals(false));
            //this.DestinatariosAgregados.RemoveAll(d=>!d.enviado);
            this.GrillaAgregadosBind();
        }

        protected void CancelPublishingButton_Click(object sender, ImageClickEventArgs e)
        {

            gridDestinatariosAgregadosPublishing.EditIndex = -1;
            this.GrillaAgregadosBind();
        }

        protected void CancelButton_Click(object sender, ImageClickEventArgs e)
        {
            gridDestinatariosAgregados.EditIndex = -1;
            this.GrillaAgregadosBind();
        }

        protected void CancelFooterButton_Click(object sender, ImageClickEventArgs e)
        {
            this.GrillaAgregadosBind();
        }

       

        protected void SaveButton_Click(object sender, ImageClickEventArgs e)
        {
            var imageButton = sender as ImageButton;
            var grid = imageButton.Parent.Parent.Parent.Parent as GridView;

            TextBox tbApellido      = (TextBox)grid.Rows[grid.EditIndex].FindControl("destAgregados_txtApellido");
            TextBox tbNombre        = (TextBox)grid.Rows[grid.EditIndex].FindControl("destAgregados_txtNombre");
            TextBox tbSegundoNombre = (TextBox)grid.Rows[grid.EditIndex].FindControl("destAgregados_txtSegundoNombre");
            TextBox tbEmail         = (TextBox)grid.Rows[grid.EditIndex].FindControl("destAgregados_txtEmail");
            CheckBox chkEnviado     = (CheckBox)grid.Rows[grid.EditIndex].FindControl("destAgregados_chkEnviado");
            Label msjEmail          = (Label)grid.Rows[grid.EditIndex].FindControl("msjEmail");

            var destinatarios = DestinatariosAgregadosOrdenados();
            if (destinatarios.Exists(i => i.Usuario.Email == tbEmail.Text && i.Usuario.Nombre != tbNombre.Text && i.Usuario.Apellido != tbApellido.Text))
            {
                msjEmail.ForeColor = System.Drawing.Color.Red;
                msjEmail.Visible = true;
                msjEmail.Text = "El destinatario ya se encuentra agregado.";
                return;
            }

            var destinatario = destinatarios[grid.EditIndex];

            destinatario.Usuario.Apellido       = tbApellido.Text;
            destinatario.Usuario.Nombre         = tbNombre.Text;
            destinatario.Usuario.SegundoNombre  = tbSegundoNombre.Text;
            destinatario.Usuario.Email          = tbEmail.Text;
            destinatario.Usuario.UserName       = tbEmail.Text;

            //Actualiza todos los datos grabados del usuario, tomando los nuevos datos de la grilla en pantalla.
            destinatario.enviado            = false;
            destinatario.Activo             = true;

            _destinatarioManager.ValidarMail(destinatario);

            gridDestinatariosAgregados.EditIndex = -1;
            this.GrillaAgregadosBind();
        }

        protected void SavePublishingButton_Click(object sender, ImageClickEventArgs e)
        {
            var imageButton = sender as ImageButton;
            var grid = imageButton.Parent.Parent.Parent.Parent as GridView;

         /*   TextBox tbApellido = (TextBox)grid.Rows[grid.EditIndex].FindControl("destAgregados_txtApellido");
            TextBox tbNombre = (TextBox)grid.Rows[grid.EditIndex].FindControl("destAgregados_txtNombre");
            TextBox tbSegundoNombre = (TextBox)grid.Rows[grid.EditIndex].FindControl("destAgregados_txtSegundoNombre");
            TextBox tbEmail = (TextBox)grid.Rows[grid.EditIndex].FindControl("destAgregados_txtEmail");
            CheckBox chkEnviado = (CheckBox)grid.Rows[grid.EditIndex].FindControl("destAgregados_chkEnviado");


            var destinatarios                                   = DestinatariosAgregadosOrdenados();
            var destinatario                                    = destinatarios[grid.EditIndex];

            destinatario.UsuarioPublishing.UsuarioApellido      = tbApellido.Text;
            destinatario.UsuarioPublishing.UsuarioNombre        = tbNombre.Text;
            destinatario.UsuarioPublishing.UsuarioSegundoNombre = tbSegundoNombre.Text;
            destinatario.UsuarioPublishing.UsuarioEmail         = tbEmail.Text;
            destinatario.UsuarioPublishing.UsuarioLogin         = tbEmail.Text;
            */
            var destinatarios = DestinatariosAgregadosOrdenados();
            var destinatario = destinatarios[grid.EditIndex];

            //Actualiza todos los datos grabados del usuario, tomando los nuevos datos de la grilla en pantalla.
            destinatario.enviado = false;
            destinatario.Activo = true;

            gridDestinatariosAgregadosPublishing.EditIndex = -1;
            this.GrillaAgregadosBind();
        }
   

        protected void gdvDestinatariosAgregados_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "eliminar")
            {
                var destinatarios = DestinatariosAgregadosOrdenados();
                var destinatario= destinatarios[Convert.ToInt32(e.CommandArgument)];
                if (destinatario.Guardado)
                {
                    destinatario.EnEliminacion = true;
                }
                else 
                {
                    this.MainDataSource.Destinatarios.Remove(destinatario);
                }
               
                this.GrillaAgregadosBind();
            }

            if (e.CommandName == "restaurar")
            {
                var destinatarios = DestinatariosAgregadosOrdenados();
                var destinatario = destinatarios[Convert.ToInt32(e.CommandArgument)];
                destinatario.EnEliminacion = false;
              
                this.GrillaAgregadosBind();
            }

         
        }

        protected void gridDestinatariosAgregadosPublishing_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "eliminar")
            {
                var destinatarios = DestinatariosAgregadosOrdenados();
                var destinatario = destinatarios[Convert.ToInt32(e.CommandArgument)];
                if (destinatario.Guardado)
                {
                    destinatario.EnEliminacion = true;
                }
                else
                {
                    this.MainDataSource.Destinatarios.Remove(destinatario);
                }

                this.GrillaAgregadosBind();
            }

            if (e.CommandName == "restaurar")
            {
                var destinatarios = DestinatariosAgregadosOrdenados();
                var destinatario = destinatarios[Convert.ToInt32(e.CommandArgument)];
                destinatario.EnEliminacion = false;

                this.GrillaAgregadosBind();
            }


        }

        protected bool EsMaterialAcademico(object nickname)
        {
            if (nickname != null)
            {
                return nickname.ToString().Trim().ToLower() == System.Configuration.ConfigurationManager.AppSettings["USUARIO_CALIDAD"].ToLower() + System.Configuration.ConfigurationManager.AppSettings["MAIL_NOTIFICACION_DOMINIO"].ToLower();
            }
            return false;
        }


        protected string ValidarEmail(object EmailVerificado)
        {

            if (EmailVerificado != null && System.Convert.ToBoolean(EmailVerificado))
                return string.Empty;
            else
                return "El e-mail del Destinatario no tiene una estructura válida";
        }

        protected bool ValidarDuplicado(object Email)
        {
            if (Destinatarios.Where(d => d.Usuario.Email.ToString() == Email.ToString()).Count() > 1)
                return true;
            else
                return false;
        }

        protected bool CheckVerificado(object InformacionCredenciales, object adnickName, object EmailVerificado)
        {
            return adnickName != null && System.Convert.ToString(adnickName) != string.Empty && System.Convert.ToBoolean(InformacionCredenciales) && System.Convert.ToBoolean(EmailVerificado);
        }

        protected string GetPassword(object password)
        {
            return _destinatarioManager.GetPassword(System.Convert.ToString(password));
        }

        protected void gridDestinatariosAgregados_dataBound(object sender, EventArgs e) {
            var grid = sender as GridView;
            foreach (GridViewRow row in grid.Rows)
            {
                if ( Destinatarios.Count == 0)
                {
                    row.Visible = false;
                    continue;
                }

                if (Destinatarios.Count > 0)
                {
                    var destinatario = Destinatarios.ElementAt(row.RowIndex);
                    if (destinatario.EnEliminacion)
                    {
                        row.ForeColor = System.Drawing.Color.Red;
                    }

                    if (Destinatarios.Where(d => d.Usuario.Email == destinatario.Usuario.Email).Count() > 1)
                    {
                        row.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }

        }

        protected void gridDestinatariosAgregadosPublishing_dataBound(object sender, EventArgs e)
        {
            var grid = sender as GridView;
            foreach (GridViewRow row in grid.Rows)
            {
                if (Destinatarios.Count == 0)
                {
                    row.Visible = false;
                    continue;
                }

                if (Destinatarios.Count > 0)
                {
                    var destinatario = Destinatarios.ElementAt(row.RowIndex);
                    if (destinatario.EnEliminacion)
                    {
                        row.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }

        }

        protected void gridDestinatariosAgregadosPublishing_RowEditing(object sender, GridViewEditEventArgs e)
        {
            var grid = sender as GridView;

            gridDestinatariosAgregadosPublishing.EditIndex = e.NewEditIndex;
            this.GrillaAgregadosBind();
        }

        protected void gridDestinatariosAgregados_RowEditing(object sender, GridViewEditEventArgs e)
        {
            var grid = sender as GridView;

            gridDestinatariosAgregados.EditIndex = e.NewEditIndex;
            this.GrillaAgregadosBind();
        }

     

        private List<DestinatarioDRM> DestinatariosAgregadosOrdenados()
        {
            if (IsEnvioDRMPublishing)
                return this.MainDataSource.Destinatarios.OrderBy(d => d.UsuarioPublishing.UsuarioApellido).ThenBy(d => d.UsuarioPublishing.UsuarioNombre).ToList();
            else
                return this.MainDataSource.Destinatarios.OrderBy(d => d.Usuario.Apellido).ThenBy(d => d.Usuario.Nombre).ToList();
        }

    

        protected void AddButton_Click(object sender, ImageClickEventArgs e)
        {
            var imageButton = sender as ImageButton;
       
            GridViewRow fRow        = gridDestinatariosAgregados.FooterRow;

            TextBox tbApellido      = (TextBox)fRow.FindControl("destAgregados_txtApellidoFooter");
            TextBox tbNombre        = (TextBox)fRow.FindControl("destAgregados_txtNombreFooter");
            TextBox tbSegundoNombre = (TextBox)fRow.FindControl("destAgregados_txtSegundoNombreFooter");
            TextBox tbEmail         = (TextBox)fRow.FindControl("destAgregados_txtEmailFooter");
            CheckBox chkEnviado     = (CheckBox)fRow.FindControl("destAgregados_chkEnviado");
            Label msjEmail          = (Label)fRow.FindControl("msjEmailFooter");
          

            DestinatarioDRM destinatario = new DestinatarioDRM();

            destinatario.Usuario.Apellido       = tbApellido.Text;
            destinatario.Usuario.Nombre         = tbNombre.Text;
            destinatario.Usuario.SegundoNombre  = tbSegundoNombre.Text;
            destinatario.Usuario.Email          = tbEmail.Text;
            destinatario.Usuario.UserName       = tbEmail.Text;

            if (this.MainDataSource.Destinatarios.Exists(i => i.Usuario.Email == tbEmail.Text))
            {
                msjEmail.ForeColor  = System.Drawing.Color.Red;
                msjEmail.Visible    = true;
                msjEmail.Text       = "El destinatario ya se encuentra agregado.";
               
                return;
            }


            destinatario.enviado            = false;
            destinatario.Activo             = true;

            _destinatarioManager.ValidarMail(destinatario);

            this.MainDataSource.Destinatarios.Add(destinatario);

            gridDestinatariosAgregados.EditIndex = -1;
            this.GrillaAgregadosBind();
        }

        public  void MostrarAlerta(string mensaje)
        {
            lblMessageError3.Text = mensaje;

            upMensaje3.Update();

            ModalPopupMessageBox3.Show();
        }
    }

    
}