using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;

namespace Lumini
{
    public partial class Contenedor : System.Web.UI.MasterPage
    {
        #region < Atributos Privados >

        public const string MateriaDigital = "materialdigital";
        public const string DRM = "drm";

        public string USER_GROUP
        {
            get { return (Session["userGroup"] == null) ? string.Empty : Session["userGroup"].ToString(); }
            set { Session.Add("userGroup", value); }
        }

        public bool IS_EDIT
        {
            get { return (bool)(Session["editar"] != null) ? bool.Parse(Session["editar"].ToString()) : false; }
            set { Session.Add("editar", value); }
        }

        public bool IS_DELETE
        {
            get { return (bool)(Session["delete"] != null) ? bool.Parse(Session["delete"].ToString()) : false; }
            set { Session.Add("delete", value); }
        }

        public bool IS_AGREGAR
        {
            get { return (bool)(Session["nuevo"] != null) ? bool.Parse(Session["nuevo"].ToString()) : false; }
            set { Session.Add("nuevo", value); }
        }

        public bool IS_OWNER
        {
            get { return (bool)(Session["owner"] != null) ? bool.Parse(Session["owner"].ToString()) : false; }
            set { Session.Add("owner", value); }
        }

        public string PAGE_NAME
        { get { return Request.Url.PathAndQuery.Replace(char.Parse("/"), char.Parse(" ")).Replace((Request.Url.Query.Length == 0) ? " " : Request.Url.Query, " ").TrimStart(); } }

        public bool IS_VISUALIZA_ESTADOS_NO_FINALES
        {
            get { return (bool)(Session["venFinales"] == null) ? false : bool.Parse(Session["venFinales"].ToString()); }
            set { Session.Add("venFinales", value); }
        }

        public List<LuminiPage> AbsolutePathSession
        {
            get
            {
                List<LuminiPage> _list;
                if (Session["AbsolutePathSession"] != null)
                    _list = (List<LuminiPage>)Session["AbsolutePathSession"];
                else
                {
                    _list = (new List<LuminiPage>());
                    Session.Add("AbsolutePathSession", _list);

                }

                if (_list.Count == 0)
                {
                    var _res = from _f in (new FuncionManager()).GetList()
                               where _f.Referencia.Contains(".aspx")
                               group _f by _f.Referencia into g
                               select new { page = g.Key, };

                    for (int i = 0; i < _res.Count(); i++)
                    {
                        LuminiPage _entity = new LuminiPage();
                        _entity.pageName = _res.ElementAt(i).page;
                        _entity.isActiva = false;

                        _list.Add(_entity);
                    }
                }    

                return _list;
            }

            set { Session.Add("AbsolutePathSession", value); }
        }


        #endregion < Atributos Privados >

        protected override void OnLoad(EventArgs e)
        {    
            DisableCache();
            try
            {
                if (!IsPostBack)
                {
                    var path = Request.Url.AbsolutePath.Replace("/", string.Empty).ToLower();
                    var page = AbsolutePathSession.Where(u => u.pageName.ToLower().Contains(path) && u.inProgress).ToList();

                    if (page.Any() && !page.ElementAt(0).pageName.ToLower().Contains(MateriaDigital) && !page.ElementAt(0).pageName.ToLower().Contains(DRM))
                        throw new Exception("Acceso Denegado") {Source = "duplicidad"};
                }
            }
            catch(Exception ex)
            {
                if (ex.Source.Equals("duplicidad"))
                {
                    if (HttpContext.Current.Session["AbsolutePathSession"] != null)
                    {
                        var path = HttpContext.Current.Request.Url.AbsolutePath.Replace("/", string.Empty).Replace("pageRefreshOnLoad", string.Empty).ToLower();
                        var page = AbsolutePathSession.Where(cp => cp.pageName.ToLower().Contains(path)).ToList();

                        if (page.Any()) page.ElementAt(0).inProgress = false;
                    }
                    AccesoDeneid();
                }
                else
                    throw;
            }
            base.OnLoad(e);
        }

        /// <summary>
        /// Denega el acceso
        /// </summary>
        void AccesoDeneid()
        {
            var isMaterialDuplicado = (Request.QueryString[BusinessLogic.Enumeraciones.EnumQueryStringPatameters.isMaterialDuplicado.ToString()] != null);
            var isVersionado = (Request.QueryString[BusinessLogic.Enumeraciones.EnumQueryStringPatameters.isMaterialVersionado.ToString()] != null);
            var isOcultarHeader = (Request.QueryString[BusinessLogic.Enumeraciones.EnumQueryStringPatameters.ocultarHeader.ToString()] != null);
            var isbuscarAsignacion = (Request.QueryString[BusinessLogic.Enumeraciones.EnumQueryStringPatameters.busquedaasignacion.ToString()] != null);
            var isManual = (Request.QueryString["isManual"] != null);
            var isReload = (Request.QueryString[BusinessLogic.Enumeraciones.EnumQueryStringPatameters.isReload.ToString()] != null);

            if(!isMaterialDuplicado && !isVersionado && !isOcultarHeader && !isbuscarAsignacion && !isManual && ! isReload )
                Response.Redirect("./denied.htm");
        }

        public void DisableCache()
        {
            Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            Response.Cache.SetValidUntilExpires(false);
            Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
        }

        protected void Page_Load(object sender, EventArgs e)
        {    
            DisableCache();
            ValidarDuplicidad();

            if (HttpContext.Current.Session["AbsolutePathSession"] != null)
            {
                var path = HttpContext.Current.Request.Url.AbsolutePath.Replace("/", string.Empty).Replace("pageRefreshOnLoad", string.Empty).ToLower();
                var page = AbsolutePathSession.Where(cp => cp.pageName.ToLower().Contains(path)).ToList();

                if (page.Any()) page.ElementAt(0).inProgress = true;
            }

            if (!IsPostBack)
            {
                CargarSeguridad(HttpContext.Current.User.Identity.Name);

                if (Request.QueryString[BusinessLogic.Enumeraciones.EnumQueryStringPatameters.ocultarHeader.ToString()] != null)
                    div_master.Visible = false;
            }
        }

        public void ValidarDuplicidad()
        {
            try
            {   
                if (!IsPostBack)
                {
                    var path = Request.Url.AbsolutePath.Replace("/", string.Empty).ToLower();
                    var page = AbsolutePathSession.Where(u => u.pageName.ToLower().Contains(path) && u.isActiva).ToList();

                    if (page.Any() && !page.ElementAt(0).pageName.ToLower().Contains(MateriaDigital) && !page.ElementAt(0).pageName.ToLower().Contains(DRM))
                        throw new Exception("Acceso Denegado") {Source = "duplicidad"};
                }
            }
            catch (Exception ex)
            {
                if (ex.Source.Equals("duplicidad"))
                {
                    if (HttpContext.Current.Session["AbsolutePathSession"] != null)
                    {
                        var path = HttpContext.Current.Request.Url.AbsolutePath.Replace("/", string.Empty).Replace("pageRefreshOnLoad", string.Empty).ToLower();
                        var page = AbsolutePathSession.Where(cp => cp.pageName.ToLower().Contains(path)).ToList();

                        if (page.Any()) page.ElementAt(0).inProgress = false;
                    }
                    AccesoDeneid();
                }
                else
                    throw;
            }           
        }

        public void CargarSeguridad(string name)
        {
            CargarNombreUsuario();
            USER_GROUP = (new BusinessLogic.Security.SecurityManager()).GetGrupoByUserDelimitado(name);
            CargarMenu();
            if (!PAGE_NAME.Contains("SinAcceso.aspx"))
                CargarSeguridad();
        }

        public string GetUserName()
        {
            return username.Text;
        }

        /// <summary>
        /// Escribo el Menu
        /// </summary>
        void CargarMenu()
        {
            MenuPrincipal.Items.Clear();
            ControlManager.Menu(MenuPrincipal, HttpContext.Current.User.Identity.Name);
            //Para poner el nombre del usuario, esta clase se encarga de obtenerlo, está en PAC.SPG.RH.Old_app_code
            //string userNameAuth = AuthenticationManager.GetDisplayName(HttpContext.Current.User.Identity.Name);
        }

        void CargarNombreUsuario()
        {

            //username.Text = HttpContext.Current.User.Identity.Name.Split(char.Parse("\\"))[1];
            username.Text = (new BusinessLogic.Security.SecurityManager()).GetDisplayName(HttpContext.Current.User.Identity.Name);
        }

        public void MostrarMensajeError(string mensaje)
        {
            CuadroMensaje1.MostrarAlerta(mensaje);
        }

        public void CargarSeguridad()
        {
            bool _e = false;
            bool _d = false;
            bool _n = false;
            bool _o = false;
            bool _a = false;
            bool _venf = false;

            if (USER_GROUP == "")
                CargarNombreUsuario();

            (new BusinessLogic.Security.SecurityManager()).ValidarAcciones(PAGE_NAME, USER_GROUP, out _e, out _d, out _n, out _o, out _a, out _venf);

            IS_AGREGAR = _n;
            IS_DELETE = _d;
            IS_EDIT = _e;
            IS_OWNER = _o;
            IS_VISUALIZA_ESTADOS_NO_FINALES = _venf;

            if (!_a)
            {
                HttpContext.Current.ApplicationInstance.CompleteRequest();
                Response.Redirect("./SinAcceso.aspx?msg=2", false);
            }
        }

        /// <summary>
        /// Aplico seguridad a controles genericos
        /// </summary>
        /// <param name="ctrolName"></param>
        /// <param name="isReadOnly"></param>
        public bool ValidarControles(string ctrolName)
        {
            bool isReadOnly = false;

            (new BusinessLogic.Security.SecurityManager()).ValidarControles(PAGE_NAME, USER_GROUP, ctrolName, out isReadOnly);

            return isReadOnly;
        }
    }


}
