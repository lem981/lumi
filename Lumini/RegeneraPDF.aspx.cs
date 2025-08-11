using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessLogic.Envios;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Security;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.BusinessLogic.Log;
using Lumini.PageControllers;
using Lumini.Interop;

namespace Lumini
{
    public partial class RegeneraPDF : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            btnRegenerar.Click += BtnRegenerar_Click;
            if (!Page.IsPostBack) {
                
            }
        }

        private void BtnRegenerar_Click(object sender, EventArgs e)
        {
            List<int> procesados = new List<int>();
            List<string> error = new List<string>();
            WordTools.RecrearPDFsMaterialesIAE(System.Convert.ToInt32(desde.Text.Trim()), System.Convert.ToInt32(hasta.Text.Trim()), ref procesados, ref error);
            foreach(int x in procesados)
            {
                txtProcesados.Text += x.ToString() + "\r\n";
            }

            foreach (string x in error)
            {
                txtError.Text += x.ToString() + "\r\n"; ;
            }

        }
    }
}