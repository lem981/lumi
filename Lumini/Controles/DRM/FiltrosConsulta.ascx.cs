using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessLogic.EnviosDRM;
using Lumini.BusinessEntities.EnviosDRM;


namespace Lumini.Controles.DRM
{
    public partial class FiltrosConsulta : System.Web.UI.UserControl
    {

        private EnvioDRMManager _envioDRMManager    = new EnvioDRMManager();
        private EstadoDRMManager _estadoDRMManager  = new EstadoDRMManager();


        public delegate void VisualizarButtonClicked(FiltroEnvioDRMWrapper filtros);
        public event VisualizarButtonClicked OnVisualizarButtonClicked;
        protected void btnVisualizar_Click(object sender, EventArgs e)
        {
                       
                if (OnVisualizarButtonClicked != null)
                {
                    var Filtros = new FiltroEnvioDRMWrapper()
                    {
                       
                        EstadoId = Convert.ToInt32(ddlEstado.SelectedValue),
                        EnvioId = String.IsNullOrEmpty(txtIdEnvio.Text) ? 0 : Convert.ToInt32(txtIdEnvio.Text),
                        FechaCreacion = txtFechaFiltro.Text,
                        Descripcion = txtEnvio.Text

                    };
                    OnVisualizarButtonClicked(Filtros);
                }
                       
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlEstado.Enabled = true;
                ddlEstado.DataSource = _estadoDRMManager.GetEstados(String.IsNullOrEmpty(txtFechaFiltro.Text) ? (DateTime?)null : Convert.ToDateTime(txtFechaFiltro.Text));
                ddlEstado.DataBind();
                ddlEstado.Items.Insert(0, new ListItem("Seleccionar Estado", "0"));
            }
        }
       


        protected void ClearDdlEstado() {
            ddlEstado.Items.Clear();
            ddlEstado.Items.Insert(0, new ListItem("Seleccionar Estado", "0"));
            ddlEstado.Enabled = false;
        }

    
    }
}