using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessLogic.Envios;
using Lumini.BusinessLogic;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic.Security;

namespace Lumini.Controles.MaterialDigital
{
    public partial class GrillaDestinatarios : System.Web.UI.UserControl
    {
        private ManagerEnviosMock _CRMMock = new ManagerEnviosMock();
        private DestinatarioManager _destinatarioManager = new DestinatarioManager();
        private ImportadorExcelManager _excelManager = new ImportadorExcelManager();
        private UsuarioManager _usuarioManager = new UsuarioManager();
        private CrmManager _crmManager = new CrmManager();
        
        public void RefreshData()
        {

            grid.DataSource = DestinatariosCRMOrdenados();
            grid.DataBind();

        }

        public void GrillaAgregadosBind()
        {
            this.TipoDocumento = new TipoDocumentoManager().GetList();
            gridDestinatariosAgregados.DataSource = DestinatariosAgregadosOrdenados();
            gridDestinatariosAgregados.DataBind();
        }

        public Envio MainDataSource
        {
            get
            {
                if (Session["mainDataSource"] == null)
                {
                    Session["mainDataSource"] = new Envio();
                }
                return Session["mainDataSource"] as Envio;
            }
            set
            {
                Session["mainDataSource"] = value;
            }
        }

        public List<Destinatario> DestinatariosAgregados {
            get
            {
                if (Session["gridAgregar"] == null)
                {
                    Session["gridAgregar"] = new List<Destinatario>();
                }
                return Session["gridAgregar"] as List<Destinatario>;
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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) {
                this.ExcelPath = null;
                this.DestinatariosAgregados = null;
            }
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            
            var list = _excelManager.GetUsuariosByExcel(this.ExcelPath);
            this.MainDataSource.Destinatarios = this.MainDataSource.Destinatarios.Concat(list).ToList();
            

            this.GrillaAgregadosBind();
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
            
            this.MainDataSource.Destinatarios.RemoveAll(d => d.Guardado.Equals(false) && d.EsOrigenCRM.Equals(false));
            //this.DestinatariosAgregados.RemoveAll(d=>!d.enviado);
            this.GrillaAgregadosBind();
        }

        protected void CancelButton_Click(object sender, ImageClickEventArgs e)
        {
            gridDestinatariosAgregados.EditIndex = -1;
            this.GrillaAgregadosBind();
        }

        protected void CancelCRMButton_Click(object sender, ImageClickEventArgs e)
        {
            grid.EditIndex = -1;
            this.RefreshData();
        }

        protected void SaveButton_Click(object sender, ImageClickEventArgs e)
        {
            var imageButton = sender as ImageButton;
            var grid = imageButton.Parent.Parent.Parent.Parent as GridView;

            TextBox tbApellido = (TextBox)grid.Rows[grid.EditIndex].FindControl("destAgregados_txtApellido");
            TextBox tbNombre = (TextBox)grid.Rows[grid.EditIndex].FindControl("destAgregados_txtNombre");
            TextBox tbSegundoNombre = (TextBox)grid.Rows[grid.EditIndex].FindControl("destAgregados_txtSegundoNombre");
            TextBox tbDocumento = (TextBox)grid.Rows[grid.EditIndex].FindControl("destAgregados_txtDocumento");
            TextBox tbEmail = (TextBox)grid.Rows[grid.EditIndex].FindControl("destAgregados_txtEmail");
            CheckBox chkEnviado = (CheckBox)grid.Rows[grid.EditIndex].FindControl("destAgregados_chkEnviado");
            CheckBox chkExcluido = (CheckBox)grid.Rows[grid.EditIndex].FindControl("destAgregados_chkExcluido");
            DropDownList ddlTipoDocumento = (DropDownList)grid.Rows[grid.EditIndex].FindControl("destAgregados_ddlTipoDocumento");
            TextBox tbEquipo = (TextBox)grid.Rows[grid.EditIndex].FindControl("destAgregados_txtEquipo");


            var destinatarios = DestinatariosAgregadosOrdenados();
            var destinatario = destinatarios[grid.EditIndex];

            destinatario.Apellido = tbApellido.Text.Trim();
            destinatario.Nombre = tbNombre.Text.Trim();
            destinatario.SegundoNombre = tbSegundoNombre.Text.Trim();
            destinatario.EMail = tbEmail.Text.Trim();
            destinatario.Equipo = tbEquipo.Text;


            //Al editar un Destinatario y guardar los cambios, el sistema reinicia las Credenciales Enviadas para que le vuelva
            //a llegar el mail que le indica el usuario y password para ingresar, ya que se supone que 
            //algun dato no estaba bien o al Destinatario no le llegó el primer mail del primer módulo.
            _destinatarioManager.EliminarCredenciales(destinatario);
            destinatario.InformacionCredenciales = false;

            //Actualiza todos los datos grabados del usuario, tomando los nuevos datos de la grilla en pantalla.
            destinatario.enviado = false;
            destinatario.Documento = tbDocumento.Text.Trim();
            destinatario.TipoDocumento = ddlTipoDocumento.SelectedValue.Trim();
            destinatario.Password = _destinatarioManager.EncryptPassword(SecurityManager.GenerarPassword(destinatario.Nombre, destinatario.Documento));
            destinatario.Excluido = chkExcluido.Checked;

            _destinatarioManager.ValidarMail(destinatario);
            
            gridDestinatariosAgregados.EditIndex = -1;
            this.GrillaAgregadosBind();
        }

        protected void SaveCRMButton_Click(object sender, ImageClickEventArgs e)
        {
            var imageButton = sender as ImageButton;
            var grid = imageButton.Parent.Parent.Parent.Parent as GridView;

            CheckBox chkEnviado = (CheckBox)grid.Rows[grid.EditIndex].FindControl("gdvDestinatarios_chkEnviado");

            var destinatarios = DestinatariosCRMOrdenados();
            var destinatario = destinatarios[grid.EditIndex];
            //En el caso que destilten el "Enviado" de un Destinatario, el sistema reinicia las Credenciales Enviadas para que le vuelva
            //a llegar el mail que le indica el usuario y password para ingresar, ya que se supone que si hay que reenviarle el mail
            //algun dato no estaba bien o al Destinatario no le llegó el primer mail del primer módulo.
            var newEstadoEnviado = chkEnviado.Checked;
            if (newEstadoEnviado != destinatario.enviado)
            {
                _destinatarioManager.EliminarCredenciales(destinatario);
                destinatario.InformacionCredenciales = false;


                destinatario.enviado = chkEnviado.Checked;
            }

            grid.EditIndex = -1;
            this.RefreshData();
        }

        protected void gdvDestinatarios_RowCommand(object sender, GridViewCommandEventArgs e) {
            if (e.CommandName == "eliminar")
            {
                var destinatarios = DestinatariosCRMOrdenados();
                var destinatario = destinatarios[Convert.ToInt32(e.CommandArgument)];
                if (destinatario.Guardado)
                {
                    destinatario.EnEliminacion = true;
                }
                else
                {
                    this.MainDataSource.Destinatarios.Remove(destinatario);
                }
                this.RefreshData();
            }

            if (e.CommandName == "restaurar")
            {
                var destinatarios = DestinatariosCRMOrdenados();
                var destinatario = destinatarios[Convert.ToInt32(e.CommandArgument)];
                destinatario.EnEliminacion = false;
                this.RefreshData();
            }


            if (e.CommandName == "bloquear") { 
                var destinatario = this.MainDataSource.Destinatarios.Where(d=>d.Documento.Equals(e.CommandArgument.ToString())).SingleOrDefault();
                
                destinatario.Activo = !(destinatario.Activo);
                this.RefreshData();
            }
           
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
                this.RefreshData();
                this.GrillaAgregadosBind();
            }

            if (e.CommandName == "restaurar")
            {
                var destinatarios = DestinatariosAgregadosOrdenados();
                var destinatario = destinatarios[Convert.ToInt32(e.CommandArgument)];
                destinatario.EnEliminacion = false;
                this.RefreshData();
                this.GrillaAgregadosBind();
            }

            if (e.CommandName == "bloquear")
            {
                var destinatario = this.MainDataSource.Destinatarios.Where(d => d.Documento.Equals(e.CommandArgument.ToString())).SingleOrDefault();

                destinatario.Activo = !(destinatario.Activo);
                this.RefreshData();
                this.GrillaAgregadosBind();
            }

        }

        protected bool EsMaterialAcademico(object nickname)
        {
            if (nickname != null)
            {
                return nickname.ToString().Trim().ToLower() == System.Configuration.ConfigurationManager.AppSettings["USUARIO_CALIDAD"].ToLower();
            }
            return false;
        }

        protected string ValidarPassword(object InformacionCredenciales, object adnickName, object password, object nombre, object documento)
        {
            if (adnickName != null && System.Convert.ToString(adnickName) != string.Empty)
            {
                string passw = SecurityManager.GenerarPassword(nombre.ToString(), documento.ToString());
                if (password != null)
                    if(System.Convert.ToBoolean(InformacionCredenciales))
                    {
                        return (_destinatarioManager.GetPassword(System.Convert.ToString(password)) != System.Convert.ToString(passw)) ? "La password ingresada en esta grilla difiere de la generada automáticamente para el Destinatario" : string.Empty;
                    }
                    else
                    {
                        return (_destinatarioManager.GetPassword(System.Convert.ToString(password)) != System.Convert.ToString(passw)) ? "La password ingresada en esta grilla difiere de la generada automáticamente para el Destinatario. Ademas la password de este Destinatario en el AD difiere de la ingresada en el envío." : "La password ingresada en esta grilla difiere de la generada automáticamente para el Destinatario.";
                    }
                else
                    return System.Convert.ToBoolean(InformacionCredenciales) ? string.Empty : "La password de este Destinatario en el AD difiere de la ingresada en el envío.";
            }
            else
                return string.Empty;
        }

        protected string ValidarPasswordCRM(object InformacionCredenciales, object adnickName, object password, object documento)
        {
            if (adnickName != null && System.Convert.ToString(adnickName) != string.Empty)
                return System.Convert.ToBoolean(InformacionCredenciales) ? string.Empty : "La password de este Destinatario en el AD difiere de la generada automáticamente.";
            else
                return string.Empty;
        }


        protected string ValidarAdNickName(object adnickName)
        {
            if (adnickName != null && System.Convert.ToString(adnickName) != string.Empty)
                return string.Empty;
            else
                return "El Destinatario no existe en el AD con este Tipo y Número de Documento";
        }

        protected string ValidarEmail(object EmailVerificado)
        {
            if (EmailVerificado != null && System.Convert.ToBoolean(EmailVerificado))
                return string.Empty;
            else
                return "El e-mail del Destinatario no tiene una estructura válida";
        }

        protected bool CheckVerificado(object InformacionCredenciales, object adnickName, object EmailVerificado)
        {
            return adnickName != null && System.Convert.ToString(adnickName) != string.Empty && System.Convert.ToBoolean(InformacionCredenciales) && System.Convert.ToBoolean(EmailVerificado);
        }

        protected string GetPassword(object password)
        {
            return _destinatarioManager.GetPassword(System.Convert.ToString(password));
        }

        protected void gridDestinatarios_dataBound(object sender, EventArgs e)
        {
            var grid = sender as GridView;
            foreach (GridViewRow row in grid.Rows) {
                var destinatario = this.MainDataSource.Destinatarios.Where(d => d.EsOrigenCRM).OrderBy(d => d.Apellido).ThenBy(d => d.Nombre).ElementAt(row.RowIndex);
                if (destinatario.EnEliminacion) {
                    row.ForeColor = System.Drawing.Color.Red;
                }
            }
        }

        protected void gridDestinatariosAgregados_dataBound(object sender, EventArgs e) {
            var grid = sender as GridView;
            foreach (GridViewRow row in grid.Rows)
            {

                var destinatario = DestinatariosAgregadosOrdenados().ElementAt(row.RowIndex);
                if (destinatario.EnEliminacion)
                {
                    row.ForeColor = System.Drawing.Color.Red;
                }
                if (row.RowType == DataControlRowType.DataRow && (row.RowState == DataControlRowState.Edit || (row.RowState.ToString() == "Alternate, Edit")))
                {
                    DropDownList ddlTipoDocumento = (DropDownList)row.FindControl("destAgregados_ddlTipoDocumento");
                    ddlTipoDocumento.DataSource = TipoDocumento;
                    ddlTipoDocumento.DataTextField = "AcronimoActiveDirectory";
                    ddlTipoDocumento.DataValueField = "AcronimoActiveDirectory";
                    ddlTipoDocumento.DataBind();
                    ddlTipoDocumento.SelectedValue = destinatario.TipoDocumento.ToUpper();
                }
            }
        }

        protected void gridDestinatariosAgregados_RowEditing(object sender, GridViewEditEventArgs e)
        {
            var grid = sender as GridView;

            gridDestinatariosAgregados.EditIndex = e.NewEditIndex;
            this.GrillaAgregadosBind();
        }

        protected void gdvDestinatarios_RowEditing(object sender, GridViewEditEventArgs e)
        {
            var grid = sender as GridView;

            grid.EditIndex = e.NewEditIndex;
            this.RefreshData();
        }
        

        private List<Destinatario> DestinatariosAgregadosOrdenados()
        {
            return this.MainDataSource.Destinatarios.Where(d => !d.EsOrigenCRM).OrderBy(d => d.Apellido).ThenBy(d => d.Nombre).ToList();
        }

        private List<Destinatario> DestinatariosCRMOrdenados()
        {
            return this.MainDataSource.Destinatarios.Where(d => d.EsOrigenCRM).OrderBy(d => d.Apellido).ThenBy(d => d.Nombre).ToList();
        }
    }
}