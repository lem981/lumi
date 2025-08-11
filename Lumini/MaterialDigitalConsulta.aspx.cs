using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessLogic.Envios;

namespace Lumini
{
    public partial class MaterialDigitalConsulta : System.Web.UI.Page
    {

        private EnvioManager _envioManager = new EnvioManager();
        protected void Page_Load(object sender, EventArgs e)
        {
            ((ScriptManager)Master.FindControl("ScriptManager1")).RegisterPostBackControl(this.pnlGrilla);
            pnlFiltros.OnVisualizarButtonClicked += new Controles.MaterialDigital.FiltrosConsulta.VisualizarButtonClicked(visualizarDatos);
        }

        protected void visualizarDatos(FiltroEnvioWrapper filtros)
        {
            try
            {
                if (String.IsNullOrEmpty(filtros.FechaCreacion))
                {
                    pnlGrilla.MainDataSource = _envioManager.GetEnvios(filtros.LineaProgramaId,filtros.TipoProgramaId,filtros.ProgramaId, filtros.EdicionId, filtros.ModuloId, filtros.MateriaId, filtros.EnvioId, filtros.EstadoId, null);
                }
                else
                {
                    pnlGrilla.MainDataSource = _envioManager.GetEnvios(filtros.LineaProgramaId,filtros.TipoProgramaId,filtros.ProgramaId, filtros.EdicionId, filtros.ModuloId, filtros.MateriaId, filtros.EnvioId, filtros.EstadoId, Convert.ToDateTime(filtros.FechaCreacion));

                }

                pnlGrilla.RefreshData();
            }
            catch (Exception ex) {
                Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.MaterialDigital, BusinessLogic.Enumeraciones.Modulos.Consulta);
               
            
            }
        }
    }
}