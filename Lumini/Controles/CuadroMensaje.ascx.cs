using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

namespace Lumini
{

    public partial class CuadroMensaje : System.Web.UI.UserControl
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            
        }
              

        public void MostrarAlerta(string mensaje)
        {

            lblMessageError.Text = mensaje;

            //hideModalPopupViaClientButton.Focus();

            upMensaje.Update();

            ModalPopupMessageBox.Show();
        }
    }
}