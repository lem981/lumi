using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PAC.SGP.AP.Crontroles
{
    public partial class MensajeProcesando : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public string UpdatePanelAsociado
        {
            set 
            {
                this.UpdateProgress2.AssociatedUpdatePanelID = value;
            }
        }
    }
}