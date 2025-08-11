using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Enumeraciones;

namespace Lumini
{
    public partial class Auditoria : System.Web.UI.Page
    {
        private MaterialAcademico maowner
        {
            get { return (MaterialAcademico)Session["maowner"]; }
            set { Session.Add("maowner", value); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
				//comento una linea
            grd1.SelectedIndexChanging += new GridViewSelectEventHandler(grd1_SelectedIndexChanging);
            btnFiltrar.Click += new ImageClickEventHandler(btnFiltrar_Click);
            if (!IsPostBack)
            {
                int _idMatarial = int.Parse((Request.QueryString[EnumQueryStringPatameters.id.ToString()] != null) ? Request.QueryString[EnumQueryStringPatameters.id.ToString()] : "0");
                maowner = (new MaterialAcademicoManager()).Get(_idMatarial);
                lblTitulo.Text = string.Format("Auditoria - {0}", maowner.Codigo);
                CargarGrilla();
            }
        }

        void btnFiltrar_Click(object sender, ImageClickEventArgs e)
        {
            CargarGrilla();
        }

        void grd1_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            HiddenField _fecha = grd1.Rows[e.NewSelectedIndex].FindControl("hfecha") as HiddenField;
            HiddenField _idObjeto = grd1.Rows[e.NewSelectedIndex].FindControl("hid_objeto") as HiddenField;
            HiddenField _iddatoNegocio = grd1.Rows[e.NewSelectedIndex].FindControl("hid_datoNegocio") as HiddenField;

            grd2.DataSource = (new AuditoriaNegocioManager()).GetAuditoriaDatos(_idObjeto.Value,_iddatoNegocio.Value,_fecha.Value);
            grd2.DataBind();            
        }

        void CargarGrilla()
        {
            grd1.DataSource = (new AuditoriaNegocioManager()).GetAuditoriaCabecera(EnumObjetoAuditoria.MATERIALACADEMICO, maowner.Id, (dteFechaVto.SelectedDate == null) ? dteFechaVto.MinDate : dteFechaVto.SelectedDate.Value 
                , txtBuscarNombre.Value);
            grd1.DataBind();            
        }
        
    }
}
