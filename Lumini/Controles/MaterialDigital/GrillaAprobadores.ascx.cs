using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessEntities.Envios;

namespace Lumini.Controles.MaterialDigital
{
    public partial class GrillaAprobadores : System.Web.UI.UserControl
    {
        public void RefreshData(IList<Aprobador> aprobadores)
        {
            this.MainDataSource = aprobadores;
            grid.DataSource = this.MainDataSource;
            grid.DataBind();

        }

        public IList<Aprobador> MainDataSource
        {
            get
            {
                if (Session["Aprobadores"] == null)
                {
                    Session["Aprobadores"] = new List<Aprobador>();
                }
                return Session["Aprobadores"] as IList<Aprobador>;
            }
            set
            {
                Session["Aprobadores"] = value;
            }
        }

       

        protected void Page_Load(object sender, EventArgs e)
        {

        }
        public delegate void AprobarButtonClicked();
        public event AprobarButtonClicked OnAprobarButtonClicked;
        public delegate void EnviarButtonClicked();
        public event EnviarButtonClicked OnEnviarButtonClicked;

        protected void btnAprobacion_click(object sender, EventArgs e) {
            if (OnAprobarButtonClicked != null) {
                OnAprobarButtonClicked();
            }
        }
        protected void btnEnviar_click(object sender, EventArgs e) {
            if (OnEnviarButtonClicked != null) {
                OnEnviarButtonClicked();
            }
        }

        public void BtnAprobacionVisible(bool visible)
        {
            this.btnAprobacion.Visible = visible;

        }
        public void BtnEnviarVisible(bool visible) {
            this.btnEnviar.Visible = visible;
        
        }
    }
}