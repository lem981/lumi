using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessEntities.EnviosDRM;
using Lumini.BusinessLogic.EnviosDRM;

namespace Lumini
{
    public partial class DRMConsulta : System.Web.UI.Page
    {

        private EnvioDRMManager _envioDRMManager = new EnvioDRMManager();
        protected void Page_Load(object sender, EventArgs e)
        {
            ((ScriptManager)Master.FindControl("ScriptManager1")).RegisterPostBackControl(this.pnlGrilla);
            pnlFiltros.OnVisualizarButtonClicked += new Controles.DRM.FiltrosConsulta.VisualizarButtonClicked(visualizarDatos);
        }

        protected void visualizarDatos(FiltroEnvioDRMWrapper filtros)
        {
            try
            {
                if (String.IsNullOrEmpty(filtros.FechaCreacion))
                {
                    pnlGrilla.MainDataSource = _envioDRMManager.GetEnvios(filtros.EnvioId, filtros.EstadoId, null, filtros.Descripcion);
                }
                else
                {
                    pnlGrilla.MainDataSource = _envioDRMManager.GetEnvios(filtros.EnvioId, filtros.EstadoId, Convert.ToDateTime(filtros.FechaCreacion), filtros.Descripcion);

                }

                pnlGrilla.RefreshData();
            }
            catch (Exception ex) {
                Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.DRM, BusinessLogic.Enumeraciones.Modulos.Consulta);
               
            
            }
        }
    }
}