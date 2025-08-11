using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessLogic.Envios;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessLogic.EnviosDRM;
using Lumini.BusinessEntities.EnviosDRM;

namespace Lumini.Controles.DRM
{
    public partial class FiltrosAprobar : System.Web.UI.UserControl
    {
        private SiplacManager _siplacService = new SiplacManager();
        private EnvioDRMManager _envioManager = new EnvioDRMManager();


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
            }
        }


        public delegate void VisualizarButtonClicked(FiltroEnvioDRMWrapper filtros);
        public event VisualizarButtonClicked OnVisualizarButtonClicked;
        protected void btnVisualizar_Click(object sender, EventArgs e)
        {
            if (OnVisualizarButtonClicked != null)
            {
                var Filtros = new FiltroEnvioDRMWrapper()
                {
                  
                    EnvioId     = String.IsNullOrEmpty(txtIdEnvio.Text)? 0: Convert.ToInt32(txtIdEnvio.Text),
                    Descripcion = txtEnvio.Text

                };
                OnVisualizarButtonClicked(Filtros);
            }
        }

    
    }
}