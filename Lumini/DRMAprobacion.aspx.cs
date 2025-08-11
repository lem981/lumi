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

namespace Lumini
{
    public partial class DRMAprobacion : System.Web.UI.Page
    {

        private EnvioDRMManager _envioManager                               = new EnvioDRMManager();
        private BusinessLogic.Security.SecurityManager _securityManager     = new BusinessLogic.Security.SecurityManager();
  
        protected void Page_Load(object sender, EventArgs e)
        {
            pnlFiltros.OnVisualizarButtonClicked += new Controles.DRM.FiltrosAprobar.VisualizarButtonClicked(visualizarDatos);
            
            if (!IsPostBack) { 
            
               
            }
        }

        protected void visualizarDatos(FiltroEnvioDRMWrapper filtros)
        {
            try
            {
                pnlGrilla.MainDataSource = _envioManager.GetEnviosAprobadores(filtros.EnvioId, filtros.Descripcion);
                pnlGrilla.RefreshData();
            }
            catch (Exception ex) {
                Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.DRM, BusinessLogic.Enumeraciones.Modulos.Aprobacion);
               
            }
        }
    }
}