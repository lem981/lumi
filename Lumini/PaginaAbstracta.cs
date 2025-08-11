using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
//prueba de tfs
namespace Lumini
{
    public class PaginaAbstracta : System.Web.UI.Page
    {
        internal void MostrarAlerta(string mensaje)
        {
            ((Contenedor)Master).MostrarMensajeError(mensaje);
        }

        internal string NombreUsuario()
        {
            return ((Contenedor)Master).GetUserName();
        }

        public bool PermitirEditar()
        {
            return ((Contenedor)Master).IS_EDIT;
        }

        public bool PermitirEliminar()
        {
            return ((Contenedor)Master).IS_DELETE;
        }

        internal bool UserIsOwner()
        {
            return (((Contenedor)Master).IS_OWNER == null) ? false : ((Contenedor)Master).IS_OWNER;
        }

        internal bool PermitirVisualizarEstadosNoFinales()
        {
            return ((Contenedor)Master).IS_VISUALIZA_ESTADOS_NO_FINALES;
        }

        internal void PermitirAlta(object btnAgregar)
        {
            switch (btnAgregar.GetType().ToString())
            {
                case "System.Web.UI.WebControls.ImageButton":
                    ((ImageButton)btnAgregar).Visible = ((Contenedor)Master).IS_AGREGAR;
                    break;

                case "System.Web.UI.WebControls.Button":
                    ((Button)btnAgregar).Visible = ((Contenedor)Master).IS_AGREGAR;
                    break;
            }
        }

        /// <summary>
        /// Valido si el usuario puede iniciar en estado de alta
        /// </summary>
        internal void PermitirAlta()
        {
            if (Request.QueryString[BusinessLogic.Enumeraciones.EnumQueryStringPatameters.id.ToString()] == null)
            {
                if (!((Contenedor)Master).IS_AGREGAR)
                {
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                    Response.Redirect("./SinAcceso.aspx?msg=2", false);
                }
            }
        }

        internal void LoadSecurity(string username)
        {
            ((Contenedor)Master).CargarSeguridad(username);
        }

        /// <summary>
        /// Aplico la seguridad a los controles genericos
        /// </summary>
        /// <param name="ctrl"></param>
        public void ActivarControlByRol(object ctrl)
        {
            if (ctrl.ToString().Contains("System.Web.UI.WebControls"))
            {
                switch (ctrl.GetType().ToString())
                {
                    case "System.Web.UI.WebControls.Button":
                    case "System.Web.UI.WebControls.ImageButton":
                    case "System.Web.UI.WebControls.Panel":
                        ((WebControl)ctrl).Visible = ((Contenedor)Master).ValidarControles(((WebControl)ctrl).ID);
                        break;

                    default:
                        ((WebControl)ctrl).Enabled = ((Contenedor)Master).ValidarControles(((WebControl)ctrl).ID);
                        break;
                }
            }

            //opera sobre los controles de ajax y telerik
            switch (ctrl.GetType().ToString())
            {
                case "Telerik.Web.UI.RadTimePicker":
                    ((Telerik.Web.UI.RadTimePicker)ctrl).Enabled = ((Contenedor)Master).ValidarControles(((Telerik.Web.UI.RadTimePicker)ctrl).ID);
                    break;

                case "Telerik.Web.UI.RadDatePicker":
                    ((Telerik.Web.UI.RadDatePicker)ctrl).Enabled = ((Contenedor)Master).ValidarControles(((Telerik.Web.UI.RadDatePicker)ctrl).ID);
                    break;

                case "AjaxControlToolkit.TabPanel":
                    ((AjaxControlToolkit.TabPanel)ctrl).Visible = ((Contenedor)Master).ValidarControles(((AjaxControlToolkit.TabPanel)ctrl).ID);
                    break;

                case "Telerik.Web.UI.RadAjaxPage":
                    ((Telerik.Web.UI.RadAjaxPage)ctrl).Visible = ((Contenedor)Master).ValidarControles(((Telerik.Web.UI.RadAjaxPage)ctrl).ID);
                    break;
            }
        }

        /// <summary>
        /// Valido si se permite la funcion según nombre
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool ActivarFuncionByName(string name)
        {
            return ((Contenedor)Master).ValidarControles(name);
        }

        public bool GetActivarControlByRol(object ctrl)
        {
            if (ctrl.ToString().Contains("System.Web.UI.WebControls"))
            {
                switch (ctrl.GetType().ToString())
                {
                    case "System.Web.UI.WebControls.Button":
                    case "System.Web.UI.WebControls.ImageButton":
                        return ((Contenedor)Master).ValidarControles(((System.Web.UI.WebControls.WebControl)ctrl).ID);

                    default:
                        return ((Contenedor)Master).ValidarControles(((System.Web.UI.WebControls.WebControl)ctrl).ID);
                }
            }

            //opera sobre los controles de ajax y telerik
            switch (ctrl.GetType().ToString())
            {
                case "Telerik.Web.UI.RadTimePicker":
                    return ((Contenedor)Master).ValidarControles(((Telerik.Web.UI.RadTimePicker)ctrl).ID);

                case "Telerik.Web.UI.RadDatePicker":
                    return ((Contenedor)Master).ValidarControles(((Telerik.Web.UI.RadDatePicker)ctrl).ID);

                case "AjaxControlToolkit.TabPanel":
                    return ((Contenedor)Master).ValidarControles(((AjaxControlToolkit.TabPanel)ctrl).ID);
            }
            return false;
        }

        public void ValidarDuplicidad()
        {
            ((Contenedor)Master).ValidarDuplicidad();
        }

        [System.Web.Services.WebMethod]
        public static void pageRefreshUnLoad()
        {
            if (HttpContext.Current.Session["AbsolutePathSession"] != null)
            {
                var absolutePathSession = (List<BusinessEntities.LuminiPage>) HttpContext.Current.Session["AbsolutePathSession"];
                var path = HttpContext.Current.Request.Url.AbsolutePath.Replace("/", string.Empty).Replace("pageRefreshUnLoad", string.Empty).ToLower();
                var page = absolutePathSession.Where(cp => cp.pageName.ToLower().Contains(path)).ToList();

                if (page.Any())
                {
                    page.ElementAt(0).isActiva = false;
                    page.ElementAt(0).inProgress = false;
                }
            }
        }

        [System.Web.Services.WebMethod]
        public static void pageRefreshOnLoad()
        {
            if (HttpContext.Current.Session["AbsolutePathSession"] != null)
            {
                var absolutePathSession = (List<BusinessEntities.LuminiPage>) HttpContext.Current.Session["AbsolutePathSession"];
                var path = HttpContext.Current.Request.Url.AbsolutePath.Replace("/", string.Empty).Replace("pageRefreshOnLoad", string.Empty).ToLower();
                var page = absolutePathSession.Where(cp => cp.pageName.ToLower().Contains(path)).ToList();

                if (page.Any())
                {
                    page.ElementAt(0).isActiva = true;
                    page.ElementAt(0).inProgress = false;
                }
            }
        }
    }
}
