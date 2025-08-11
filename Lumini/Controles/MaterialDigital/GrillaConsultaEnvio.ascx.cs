using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessLogic.Envios;
using System.IO;

namespace Lumini.Controles.MaterialDigital
{
    public partial class GrillaConsultaEnvio : System.Web.UI.UserControl
    {

        private const string MENSAJE_CONFIRMACION_ELIMINAR = "¿Desea borrar de forma pemanente el envío: ";
        EnvioManager _envioManager = new EnvioManager();
        private SiplacManager _siplacService = new SiplacManager();
        public List<Envio> MainDataSource
        {
            get
            {
                if (Session["mainDataSourceConsulta"] == null)
                {
                    Session["mainDataSourceConsulta"] = new List<Envio>();
                }
                return Session["mainDataSourceConsulta"] as List<Envio>;
            }
            set
            {
                Session["mainDataSourceConsulta"] = value;
            }
        }

        public int IdEliminar {
            get
            {
                return Convert.ToInt32(Session["IdEliminar"]) ;
            }
            set
            {
                Session["IdEliminar"] = value;
            }
        }

        public void RefreshData() {
            foreach (var envio in this.MainDataSource)
            {
                var modulos= _siplacService.GetModulos(envio.IdPrograma);
                envio.FEM = modulos.SingleOrDefault(m => m.Id.Equals(envio.IdModulo)).FechaFEM.ToShortDateString();
                
            }
            gridConsultaEnvio.DataSource = this.MainDataSource;
            gridConsultaEnvio.DataBind();
        
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack){
                this.MainDataSource = null;
                this.IdEliminar = -1;
            }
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

        protected void gridConsultaEnvio_rowCommand(object sender, GridViewCommandEventArgs e) { 
            switch (e.CommandName){
                case "Eliminar":
                    try
                    {
                        this.IdEliminar = Convert.ToInt32(e.CommandArgument);
                        lblPopUpHeader.Text = "Advertencia";
                        lblPopUpText.Text = MENSAJE_CONFIRMACION_ELIMINAR + this.IdEliminar + "?";
                        popUpUpdatePanel.Update();
                        popUpExtender.Show();
                        

                    }
                    catch (Exception ex) { 
                    
                    }
                    break;
                case "Editar":
                    Response.Redirect("./MaterialDigitalDefault.aspx?id=" + Convert.ToInt32(e.CommandArgument), false);
                    break;
                case "verRechazo":
                    var envio = this.MainDataSource.Single(en => en.IdEnvio.Equals(Convert.ToInt32(e.CommandArgument)));
                    var split = envio.MotivoUltimoRechazo.Split('|');
                    ltrlMotivos.Text = "<ul>";
                    foreach (var item in split) {
                        ltrlMotivos.Text += "<li>" + item + "</li>";
                    }
                    ltrlMotivos.Text += "</ul>";

                    motivosRechazoUpdatePanel.Update();
                    MotivosPopupExtender.Show();
                    break;
            }
        }

        protected void eliminarEnvio(int id) {
                var directorioEnvio=System.Configuration.ConfigurationManager.AppSettings["MATERIAL_DESTINO_ENVIO"]+id.ToString();
                if(Directory.Exists(directorioEnvio)){
                    Directory.Delete(directorioEnvio,true);
                }
                _envioManager.Delete(id);
                this.MainDataSource.RemoveAll(en => en.IdEnvio.Equals(id));
                this.RefreshData();
           
        }

        protected void btnAceptar_onClick(object sender, EventArgs e) {
            try
            {
                this.eliminarEnvio(this.IdEliminar);
            }
            catch (Exception ex)
            {
                Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.MaterialDigital, BusinessLogic.Enumeraciones.Modulos.MostrarDatos);
               
                lblPopUpHeader.Text = "Error";
                lblPopUpText.Text = "Ocurrió un error al eliminar el envío";
                popUpUpdatePanel.Update();
                popUpExtender.Show();
            }
            
        }

        protected void btnCerrar_onClick(object sender, EventArgs e) {
            ltrlMotivos.Text = string.Empty;
            motivosRechazoUpdatePanel.Update();
            MotivosPopupExtender.Hide();
        }
    }
}