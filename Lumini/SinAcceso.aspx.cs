using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using System.Configuration;


namespace Lumini
{
    public partial class SinAcceso : System.Web.UI.Page
    {
                
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (Request.QueryString["msg"] != null)
                {
                    switch (Request.QueryString["msg"].ToString())
                    { 
                        case "1":
                            lblSinPermiso.Text = "No posees permisos para visualizar este tipo de material";
                            break;

                        case "2":
                            lblSinPermiso.Text = "No posee permisos para dar de alta en este formulario.";
                            break;
                    }
                }
            }
        }



        protected void Volver_Click(object sender, EventArgs e)
        {

            Response.Redirect("./Recursos.aspx");

        }
    }
}