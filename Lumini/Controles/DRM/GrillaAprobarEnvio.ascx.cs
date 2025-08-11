using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessLogic.Envios;
using Lumini.BusinessLogic.EnviosDRM;
using Lumini.BusinessEntities.EnviosDRM;

namespace Lumini.Controles.DRM
{
    public partial class GrillaAprobarEnvio : System.Web.UI.UserControl
    {
        private const string VALOR_RECHAZADO                                    = "1";
        private MotivoRechazoDRMManager _motivoManager                          = new MotivoRechazoDRMManager();
        private EnvioDRMManager _envioManager                                   = new EnvioDRMManager();
        private NotificacionAprobadorDRMManager _notiAprobadorDRMManager        = new NotificacionAprobadorDRMManager();
        private BusinessLogic.Security.SecurityManager _securityManager         = new BusinessLogic.Security.SecurityManager();
        public List<EnvioDRM> MainDataSource
        {
            get
            {
                if (Session["mainDataSourceAprobar"] == null)
                {
                    Session["mainDataSourceAprobar"] = new List<EnvioDRM>();
                }
                return Session["mainDataSourceAprobar"] as List<EnvioDRM>;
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
            EnvioDRM envio = this.MainDataSource.Single(en => en.IdEnvio.Equals(Convert.ToInt32(e.CommandArgument)));
            switch (e.CommandName)
            {
                case "Aprobar":

                    try
                    {

                        if (DateTime.Compare(DateTime.Now, envio.FechaCaducidad) > 0)
                            throw new Exception("No se puede Aprobar el Envío DRM: " + envio.Descripcion + ", ya que se encuentra caducado.");

                        _envioManager.AprobarEnvio(envio, Page.User.Identity.Name);

                        var mailDominio = System.Configuration.ConfigurationSettings.AppSettings["MAIL_NOTIFICACION_DOMINIO"];
                        var destinatarios = new List<string> { envio.UsuarioCreacion + mailDominio };

                        if (envio.UsuarioCreacion != envio.UsuarioModificacion && !String.IsNullOrEmpty(envio.UsuarioModificacion))
                            destinatarios.Add(envio.UsuarioModificacion + mailDominio);

                        new NotificacionAprobadorDRMManager().SendMail(destinatarios, "Envío Aprobado - " + envio.IdEnvio.ToString() + " - " + envio.Descripcion.Trim(), "El envío (" + envio.Descripcion.Trim() + ") " +envio.IdEnvio + " ha sido aprobado");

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
                  //  MotivosRepeater.DataSource = _motivoManager.GetList();
                   // MotivosRepeater.DataBind();
                    popUpRechazoUpdatePanel.Update();
                    popUpExtenderRechazo.Show();
                    
                    break;
            }
        }

       
        protected void btnRechazar_onClick(object sender, EventArgs e)
        {
            try
            {
                var envio = this.MainDataSource.Single(en => en.IdEnvio.Equals(this.IdEnvioAprobacion));
                string motivoRechazo = string.Empty;


                if (!String.IsNullOrEmpty(txtComentarioGeneral.Text))
                {
                    motivoRechazo += "Comentario: " + txtComentarioGeneral.Text;
                }

                List<string> destinatarios = new List<string>();
                destinatarios.Add(envio.UsuarioCreacion + System.Configuration.ConfigurationManager.AppSettings["MAIL_NOTIFICACION_DOMINIO"]);

                //Se suman las personas de CPGD de Lumini como destinatarios de mail cada vez que se rechaze un envío DRM.
                var destinatariosDeRechazo = new AprobadorDRMManager().GetDestinatariosDeRechazo();
                foreach(string d in destinatariosDeRechazo)
                {
                    destinatarios.Add(d);
                }

                var body = this.ArmarBody(envio, motivoRechazo);
                _notiAprobadorDRMManager.SendMail(destinatarios, "Rechazo Envío:" + envio.IdEnvio, body);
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

        private string ArmarBody(EnvioDRM envio, string motivos)
        {
            string body = "El envío (" + envio.IdEnvio + " - " + envio.Descripcion + ")  ha sido rechazado.</br></br> Contiene los siguientes tipos de errores y motivos: </br></br>" + motivos.Replace("|", "</br>");
            return body;
        }


        protected static Control FindControlRecursive(Control root, string id)
        {
            if (root.ID == id)
                return root;

            return root.Controls.Cast<Control>()
               .Select(c => FindControlRecursive(c, id))
               .FirstOrDefault(c => c != null);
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