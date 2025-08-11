using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.ServiceModel;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.BusinessLogic.Log;

namespace Lumini
{
    public partial class PalabrasClavesEditar : PaginaAbstracta
  {
       #region Constantes


        private const string TITULO_DOCUMENTO = "Palabras Claves - Edición";
        private const string TITULO_PAGINA = "Palabras Claves";
        private const string PAGINA_LISTADO = "PalabrasClaves.aspx";


        #endregion


        #region Propiedades


        int ID
        {
            get { return (int)ViewState["ID"]; }
            set { ViewState["ID"] = value; }
        }

        byte[] ts
        {
            get { return (byte[])ViewState["ts"]; }
            set { ViewState["ts"] = value; }
        }

        bool esNuevo
        {
            get { return ID == 0; }
        }

        string TituloDocumento
        {
            get { return TITULO_DOCUMENTO; }
        }

        string TituloPagina
        {
            get { return TITULO_PAGINA; }
        }

        Modulos Modulo
        {
            get { return Modulos.PalabrasClaves; }
        }


        #endregion


        #region Eventos del Form


        protected void Page_Load(object sender, EventArgs e)
        {
            Inicializacion();
            if (!IsPostBack)
            {
                if (!esNuevo)
                    Cargar();
            }
        }

        void btnCancelar_Click(object sender, ImageClickEventArgs e)
        {
            VolverAListado();
        }

        void btnGrabar_Click(object sender, ImageClickEventArgs e)
        {
            try{
                Grabar();
            }
            catch (Exception ex){
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), esNuevo?Procesos.Alta:Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }


        #endregion


        #region Inicialización


        void Inicializacion()
        {
            IniPropiedades();
            IniBotones();
            IniValidaciones();
        }

        void IniPropiedades()
        {
            this.Title = TituloDocumento;
            spaTitulo.InnerHtml = TituloPagina;
            ID = 0;
            if (Request.QueryString["ID"] != null && Request.QueryString["ID"] != string.Empty)
                ID = Convert.ToInt32(Request.QueryString["ID"]);
        }

        void IniBotones()
        {
            btnCancelar.Click += new ImageClickEventHandler(btnCancelar_Click);
            btnGrabar.Click += new ImageClickEventHandler(btnGrabar_Click);
        }

        void IniValidaciones()
        {
            rfvDescripcion.ErrorMessage = RegionManejador.DESC_VALID_OBLIGATORIO;
            

        }


        #endregion


        #region Carga


        void Cargar()
        {
                       
            BusinessEntities.PalabraClave _entidad = (new PalabraClaveManager()).Get(ID);
            
            //TODO: pendiente para palabras clave           
            txtDescripcion.Text = _entidad.Descripcion;
            //ts = entidad.Ts;
        }
        
        #endregion


        #region Pantalla listado

        void VolverAListado()
        {
            Response.Redirect(PAGINA_LISTADO);
        }

        #endregion


        #region Persistencia


        void Grabar()
        {
            bool bNuevo;
            PalabraClave entidad = new PalabraClave();
            entidad.Id = ID;
            entidad.Ts = ts;
            entidad.Descripcion = txtDescripcion.Text;

            //RegionManejador manejador = new RegionManejador();
            PalabraClaveManager manejador = new PalabraClaveManager();
            manejador.Grabar(entidad);

            // Recupero la entidad guardada por su descripción para obtener el ID que se le asigno.
            if (entidad.Id == 0)
            {
                entidad = manejador.Get(txtDescripcion.Text);
                bNuevo = true;
            }
            else
            {
                bNuevo = false;
            }

            // Grabo en la lista de Sharepoint "Palabras Clave", el nuevo item ingresado (Id y Descripcion).
            GrabarEnListaSP(entidad.Id, entidad.Descripcion, bNuevo);

            VolverAListado();
        }

        /// <summary>
        /// Agrega la nueva palabra clave a la lista homonima en Profesores & Investigación de www.iae.edu.ar.
        /// </summary>
        /// <param name="descripcion"></param>
        /// <returns></returns>
        bool GrabarEnListaSP(int luminiId, string descripcion, bool bNuevo)
        {
            bool resultado = false;

            SharePointLists.ListsSoapClient lsc = new SharePointLists.ListsSoapClient();

            try
            {
                string user = System.Configuration.ConfigurationManager.AppSettings["user"];
                string pass = System.Configuration.ConfigurationManager.AppSettings["pass"];
                string domi = System.Configuration.ConfigurationManager.AppSettings["domi"];

                lsc.ClientCredentials.Windows.ClientCredential = new System.Net.NetworkCredential(user, pass, domi);
                lsc.ClientCredentials.Windows.AllowedImpersonationLevel = System.Security.Principal.TokenImpersonationLevel.Impersonation;

                XElement new_item = null;
                int IDListSharepoint = 0;

                if (bNuevo == true)
                {
                    new_item = new XElement("Batch", new XAttribute("OnError", "Continue"), new XAttribute("ListVersion", "1"),
                                        new XElement("Method", new XAttribute("ID", "1"), new XAttribute("Cmd", "New"), new XElement("Field",
                                        new XAttribute("Name", "LuminiID"), luminiId), new XElement("Field",
                                        new XAttribute("Name", "Title"), descripcion)));
                }
                else
                {
                    IDListSharepoint = ObtenerIDListaSP(lsc, luminiId);

                    if (IDListSharepoint != 0)
                    {
                        // Realiza un update sobre la lista de sharepoint.
                        new_item = new XElement("Batch", new XAttribute("OnError", "Continue"), new XAttribute("ListVersion", "1"),
                                            new XElement("Method", new XAttribute("ID", "1"), new XAttribute("Cmd", "Update"), new XElement("Field",
                                            new XAttribute("Name", "ID"), IDListSharepoint), new XElement("Field",
                                            new XAttribute("Name", "Title"), descripcion)));
                    }
                    else
                    {
                        new_item = new XElement("Batch", new XAttribute("OnError", "Continue"), new XAttribute("ListVersion", "1"),
                                            new XElement("Method", new XAttribute("ID", "1"), new XAttribute("Cmd", "New"), new XElement("Field",
                                            new XAttribute("Name", "LuminiID"), luminiId), new XElement("Field",
                                            new XAttribute("Name", "Title"), descripcion)));
                    }
                }
                
                try
                {
                    lsc.UpdateListItems("Palabras Clave", new_item);

                    resultado = true;
                }
                catch (TimeoutException tOut)
                {
                    // Handle the timeout exception.
                    lsc.Abort();
                }
                catch (CommunicationException cException)
                {
                    // Handle the communication exception.
                    lsc.Abort();
                }
            }
            catch (Exception e)
            {
                // Ver que devuelve Exepción.
                lsc.Abort();
            }

            return resultado;
        }

        /// <summary>
        /// Obtiene el Id que asigno sharepoint al momento de insertar el nuevo items, y que es requerido para borrar o actualizar un item.
        /// </summary>
        /// <param name="lsc"></param>
        /// <param name="luminiId"></param>
        /// <returns>Valor campo ID en la lista <see cref="Palabras Clave"/> en sharepoint.</returns>
        int ObtenerIDListaSP(SharePointLists.ListsSoapClient lsc, int luminiId)
        {
            int ID = 0;

            XDocument xdoc = XDocument.Parse(lsc.GetListItems("Palabras Clave", null, null, null, null, null, null).ToString());
            
            var query = (from x in xdoc.Elements().First().Elements().First().Elements().Where(v => v.Attribute("ows_LuminiID").Value.Split(".".ToCharArray())[0] == luminiId.ToString())
                         select new
                         {
                             ID = x.Attribute("ows_ID").Value,
                             LuminiID = x.Attribute("ows_LuminiID").Value.Split(".".ToCharArray())[0],
                             Title = x.Attribute("ows_Title").Value
                         });

            ID = int.Parse(query.ToList()[0].ID.ToString());

            return ID;
        }

        #endregion

        protected void btnGrabar_Click1(object sender, ImageClickEventArgs e)
        {

        }

    }
}
