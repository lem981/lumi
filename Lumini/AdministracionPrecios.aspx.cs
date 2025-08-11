using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessLogic;
using System.Globalization;

namespace Lumini
{
    public partial class AdministracionPrecios : PaginaAbstracta
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CultureInfo culturaUSA = new CultureInfo("ES-AR");
            culturaUSA.NumberFormat.CurrencySymbol = "USD ";
            System.Threading.Thread.CurrentThread.CurrentCulture = culturaUSA;
            btnRefresh.Click += new EventHandler(btnRefresh_Click);
            btnAgregar.Click += new ImageClickEventHandler(btnAgregar_Click);
            LoadSecurity(HttpContext.Current.User.Identity.Name);
            PermitirAlta(btnAgregar);
            CargarGrilla();
        }

        void btnAgregar_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("./EditarPrecios.aspx?id=0");
        }

        void btnRefresh_Click(object sender, EventArgs e)
        {
            CargarGrilla();
        }
  

        /// <summary>
        /// Cargo la grilla principal
        /// </summary>
        void CargarGrilla()
        {
            //grdPrecios.DataSource = (new ListaPreciosManager()).ListaPreciosDs();
            //grdPrecios.DataBind();                
            grd1.DataSource = (new ListaPreciosManager()).ListaPreciosDs(PermitirEditar());
            grd1.DataBind();

            if (!inpid.Value.Equals(string.Empty))
            {
                grdExcepciones.DataSource = (new ListaPreciosManager()).ListaPreciosExcepciones(int.Parse(inpid.Value));
                grdExcepciones.DataBind();
            }

            if (grdExcepciones.Items.Count > 0)
                grdExcepciones.Caption = string.Empty;
            else
                grdExcepciones.Caption = "No se encontraron excepciones para el tipo de material seleccionado";
        }
    }
}
