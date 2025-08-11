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
    public partial class MaterialDigitalAprobacion : System.Web.UI.Page
    {



        private EnvioManager _envioManager = new EnvioManager();
        private BusinessLogic.Security.SecurityManager _securityManager = new BusinessLogic.Security.SecurityManager();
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

        protected void Page_Load(object sender, EventArgs e)
        {
            pnlFiltros.OnVisualizarButtonClicked += new Controles.MaterialDigital.FiltrosAprobar.VisualizarButtonClicked(visualizarDatos);
            
            if (!IsPostBack) { 
            
                this.EsSecretaria = _securityManager.UserIsInGroup(Page.User.Identity.Name, System.Configuration.ConfigurationManager.AppSettings["GRUPO_SECRETARIAS"]);
            }
        }

        protected void visualizarDatos(FiltroEnvioWrapper filtros)
        {
            try
            {
                if (this.EsSecretaria)
                {

                    var secretaria = Page.User.Identity.Name.Substring(Page.User.Identity.Name.IndexOf("\\") + 1);
                    pnlGrilla.MainDataSource = _envioManager.GetEnviosSecretaria(filtros.LineaProgramaId,filtros.TipoProgramaId, filtros.ProgramaId, filtros.EdicionId, filtros.ModuloId, filtros.MateriaId, filtros.EnvioId, secretaria);
                    pnlGrilla.RefreshData();
                }
                else
                {

                    pnlGrilla.MainDataSource = _envioManager.GetEnviosAprobadores(filtros.LineaProgramaId,filtros.TipoProgramaId, filtros.ProgramaId, filtros.EdicionId, filtros.ModuloId, filtros.MateriaId, filtros.EnvioId);
                    pnlGrilla.RefreshData();
                }
            }
            catch (Exception ex) {
                Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.MaterialDigital, BusinessLogic.Enumeraciones.Modulos.Aprobacion);
               
            }
        }
    }
}