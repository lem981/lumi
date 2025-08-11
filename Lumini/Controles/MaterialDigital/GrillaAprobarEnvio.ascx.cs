using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessLogic.Envios;

namespace Lumini.Controles.MaterialDigital
{
    public partial class GrillaAprobarEnvio : System.Web.UI.UserControl
    {
        private const string VALOR_RECHAZADO = "1";
        private MotivoRechazoManager _motivoManager = new MotivoRechazoManager();
        private EnvioManager _envioManager = new EnvioManager();
        private NotificacionSecretariaManager _notificacionSecretariaManager = new NotificacionSecretariaManager();

        private BusinessLogic.Security.SecurityManager _securityManager = new BusinessLogic.Security.SecurityManager();
        public List<Envio> MainDataSource
        {
            get
            {
                if (Session["mainDataSourceAprobar"] == null)
                {
                    Session["mainDataSourceAprobar"] = new List<Envio>();
                }
                return Session["mainDataSourceAprobar"] as List<Envio>;
            }
            set
            {
                Session["mainDataSourceAprobar"] = value;
            }
        }

        public int IdEnvioAprobacion
        {
            get
            {
                return Convert.ToInt32(Session["IdEnvioAprobacion"]);
            }
            set
            {
                Session["IdEnvioAprobacion"] = value;
            }
        }

        public bool EsSecretaria
        {
            get
            {
                return Convert.ToBoolean(Session["EsSecretaria"]);
            }
            set
            {
                Session["EsSecretaria"] = value;
            }

        }

        public void RefreshData()
        {
            gridAprobarEnvio.DataSource = this.MainDataSource;
            gridAprobarEnvio.DataBind();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                this.MainDataSource = null;
                this.IdEnvioAprobacion = -1;
            }

        }

        protected void gridAprobarEnvio_rowCommand(object sender, GridViewCommandEventArgs e)
        {
            Envio envio = this.MainDataSource.Single(en => en.IdEnvio.Equals(Convert.ToInt32(e.CommandArgument)));
            switch (e.CommandName)
            {
                case "Revision":
                    try
                    {
                        this.IdEnvioAprobacion = Convert.ToInt32(e.CommandArgument);
                        txtComentarioPreAprobacion.Text = string.Empty;
                        ddlSecretarias.DataSource = _securityManager.GetSecretarias();
                        ddlSecretarias.DataBind();
                        ddlSecretarias.Items.Insert(0, new ListItem("Seleccionar Secretaria", "0"));
                        popUpUpdatePanelPreAprobacion.Update();
                        popUpExtenderPreAprobacion.Show();
                    }

                    catch (Exception ex)
                    {
                        Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.MaterialDigital, BusinessLogic.Enumeraciones.Modulos.Aprobacion);

                        lblPopUpError.Text = ex.Message;
                        popUpUpdatePanelError.Update();
                        popUpExtenderError.Show();
                    }

                    break;
                case "Aprobar":

                    try
                    {
                        _envioManager.AprobarEnvio(envio, Page.User.Identity.Name);

                        var mailDominio = System.Configuration.ConfigurationSettings.AppSettings["MAIL_NOTIFICACION_DOMINIO"];
                        var destinatarios = new List<string> { envio.UsuarioCreacion + mailDominio };

                        if (envio.UsuarioCreacion != envio.UsuarioModificacion && !String.IsNullOrEmpty(envio.UsuarioModificacion))
                            destinatarios.Add(envio.UsuarioModificacion + mailDominio);

                        new NotificacionSecretariaManager().SendMail(destinatarios, "Envío Aprobado - " + envio.Programa + " - " + envio.Modulo.Trim(), "El envío " + envio.IdEnvio + " ha sido aprobado");

                        this.MainDataSource.RemoveAll(en => en.IdEnvio.Equals(envio.IdEnvio));
                        this.RefreshData();
                    }
                    catch (Exception ex)
                    {
                        Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.MaterialDigital, BusinessLogic.Enumeraciones.Modulos.Aprobacion);

                        lblPopUpError.Text = ex.Message;
                        popUpUpdatePanelError.Update();
                        popUpExtenderError.Show();
                    }
                    break;
                case "Rechazar":

                    this.IdEnvioAprobacion = Convert.ToInt32(e.CommandArgument);
                    lblPopUpHeader.Text = "Motivos de Rechazo";
                    txtComentarioGeneral.Text = string.Empty;
                    MotivosRepeater.DataSource = _motivoManager.GetList();
                    MotivosRepeater.DataBind();
                    popUpRechazoUpdatePanel.Update();
                    popUpExtenderRechazo.Show();
                    
                    break;
            }
        }

        protected void btnSolicitarPreAprobacion_click(object sender, EventArgs e)
        {

            try
            {
                var envio = this.MainDataSource.Single(en => en.IdEnvio.Equals(this.IdEnvioAprobacion));

                var split = ddlSecretarias.SelectedItem.Value.Split('|');
                
                Secretaria secretaria = new Secretaria() { EMail = split[0], NickAD = split[1] };
                _envioManager.PreaprobacionSolicitada(envio, secretaria, txtComentarioPreAprobacion.Text, Page.User.Identity.Name);
                new ReflectionManager().setId(envio.estado, "IdEstado", (int)EnvioManager.EstadoEnvio.PreAprobacionSolicitada);
                envio.estado.Nombre = "Pre Aprobacion Solicitada";
                txtComentarioPreAprobacion.Text = string.Empty;
                popUpUpdatePanelPreAprobacion.Update();
                popUpExtenderPreAprobacion.Hide();
                if(this.EsSecretaria)
                    this.MainDataSource.RemoveAll(en => en.IdEnvio.Equals(envio.IdEnvio));
                this.RefreshData();
            }
            catch (Exception ex)
            {
                Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.MaterialDigital, BusinessLogic.Enumeraciones.Modulos.Aprobacion);

                lblPopUpError.Text = ex.Message;
                popUpUpdatePanelError.Update();
                popUpExtenderError.Show();
            }

        }

        protected void btnRechazar_onClick(object sender, EventArgs e)
        {
            try
            {
                var envio = this.MainDataSource.Single(en => en.IdEnvio.Equals(this.IdEnvioAprobacion));
                string motivoRechazo = string.Empty;
                bool HorarioRechazado = false;

                foreach (RepeaterItem item in MotivosRepeater.Items)
                {
                    DropDownList ddlEstado = (DropDownList)FindControlRecursive(item, "ddlEstado");
                    Label lblMotivo = (Label)FindControlRecursive(item, "lblMotivo");
                    TextBox txtComentario = (TextBox)FindControlRecursive(item, "txtComentario");

                    if (ddlEstado.SelectedValue == VALOR_RECHAZADO)
                    {
                        motivoRechazo += lblMotivo.Text + ": " + txtComentario.Text.Trim() + " | ";
                        if (lblMotivo.Text == "Horario")
                        {
                            HorarioRechazado = true;
                        }
                    }
                }

                txtComentarioGeneral.Text = txtComentarioGeneral.Text.Substring(txtComentarioGeneral.Text.IndexOf(",") + 1);
                if (!String.IsNullOrEmpty(txtComentarioGeneral.Text))
                {
                    motivoRechazo += "Comentario: " + txtComentarioGeneral.Text;
                }

                List<string> destinatarios = new List<string>();
                destinatarios.Add(envio.UsuarioCreacion + System.Configuration.ConfigurationManager.AppSettings["MAIL_NOTIFICACION_DOMINIO"]);

                //Se agrega a los destinatarios de Envíos Rechazados por cualquier motivo:
                var mailsRechazo = System.Configuration.ConfigurationManager.AppSettings["MAIL_NOTIFICACION_RECHAZO_GENERICO"].ToString();
                var lstMailsRechazo = mailsRechazo.Split(',').ToList<string>();
                lstMailsRechazo.ForEach(m => destinatarios.Add(m.Trim()));

                if (HorarioRechazado)
                {
                    var destinatarioNotificacion = System.Configuration.ConfigurationManager.AppSettings["MAIL_NOTIFICACION_HORARIO"];
                    destinatarios.Add(destinatarioNotificacion);
                }

                var body = this.ArmarBody(envio, motivoRechazo);
                _notificacionSecretariaManager.SendMail(destinatarios, "Rechazo Envío:" + envio.IdEnvio, body);
                envio.MotivoUltimoRechazo = motivoRechazo;

                _envioManager.RechazarEnvio(envio, Page.User.Identity.Name);
                popUpRechazoUpdatePanel.Update();
                popUpExtenderRechazo.Hide();
                this.MainDataSource.RemoveAll(en => en.IdEnvio.Equals(envio.IdEnvio));
                this.RefreshData();

            }
            catch (Exception ex)
            {
                lblPopUpError.Text = ex.Message;
                popUpUpdatePanelError.Update();
                popUpExtenderError.Show();
            }
        }

        private string ArmarBody(Envio envio, string motivos)
        {
            string body = "El envío (" + envio.IdEnvio + ") para el modulo " + envio.Modulo.Trim() + " del programa " + envio.Programa.Trim() + " ha sido rechazado.</br></br> Contiene los siguientes tipos de errores y motivos: </br></br>" + motivos.Replace("|", "</br>");
            return body;
        }

        protected void gridAprobar_databound(object sender, EventArgs e)
        {
            var grid = sender as GridView;

            if (this.EsSecretaria)
            {
                grid.Columns[10].Visible = false;
            }
            else
            {
                grid.Columns[10].Visible = true;
                foreach (GridViewRow row in gridAprobarEnvio.Rows)
                {
                    var envio = this.MainDataSource[row.RowIndex];
                    if (envio != null)
                    {
                        if (envio.IdEstado == (int)EnvioManager.EstadoEnvio.PreAprobacionSolicitada)
                        {
                            var btnAprobacion = (Button)row.Cells[10].FindControl("btnPreAprobacion");
                            if (btnAprobacion != null)
                            {
                                btnAprobacion.Enabled = false;
                            }
                        }
                    }
                }
            }

            

           
        }


        protected static Control FindControlRecursive(Control root, string id)
        {
            if (root.ID == id)
                return root;

            return root.Controls.Cast<Control>()
               .Select(c => FindControlRecursive(c, id))
               .FirstOrDefault(c => c != null);
        }

        protected void btnPopUpPreAprobacionClose_Click(object sender, EventArgs e)
        {
            txtComentarioPreAprobacion.Text = string.Empty;
            popUpUpdatePanelPreAprobacion.Update();
            popUpExtenderPreAprobacion.Hide();
        }

        protected void btnPopUpClose_click(object sender, EventArgs e)
        {
            popUpRechazoUpdatePanel.Update();
            popUpExtenderRechazo.Hide();

        }

        protected string TruncarLabel(object text, int c)
        {
            if (text != null)
            {

                if (text.ToString().Length > c)
                {
                    return text.ToString().Remove(c) + "...";
                }
                else
                {
                    return text.ToString();
                }
            }
            return string.Empty;
        }

        protected void motivosRepeater_dataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
            {
                DropDownList d = (DropDownList)e.Item.FindControl("ddlEstado");
                TextBox t = (TextBox)e.Item.FindControl("txtComentario");

                d.Attributes.Add("onchange", string.Format("HideTextBox('{0}', '{1}');", d.ClientID, t.ClientID));
            }

        }

    }
}