using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml.Linq;
using Lumini.BusinessLogic;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic.Enumeraciones;
using System.Text;

namespace Lumini
{
    public partial class Index : PaginaAbstracta // System.Web.UI.Page
    {
         List<Persona> lPersonas
        {
            get { return (List<Persona>)Session["persona"]; }
            set { Session.Add("persona", value); }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            MaterialAcademico _ma = (new MaterialAcademicoManager()).Get(16);
            if (!IsPostBack)
            {
                lPersonas = (new PersonaManager()).GetList();
                LlenarPopulateDataIntellisense();
               
            }
        }

        /// <summary>
        /// Este metodo llena el populateData del control Textbox con Intellisense
        /// </summary>
        private void LlenarPopulateDataIntellisense()
        {
            try
            {
                StringBuilder srt = new StringBuilder();
                srt.Append("<script type=\"text/javascript\"> $(function() {var availableTags = [");
                srt.Append(BuildIntellisense(CreatePopulateDataPersonas(lPersonas)));
                srt.Append("];$(\"#" + txtNombresTags.ClientID + "\").autocomplete({max: 15,source: availableTags});});</script>");
                Page.RegisterStartupScript("javaScriptForClient", srt.ToString());
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// Arma el intellisense con una lista de strings
        /// </summary>
        /// <param name="lista"></param>
        /// <returns></returns>
        protected string BuildIntellisense(List<string> lista)
        {
            try
            {
                StringBuilder str = new StringBuilder();
                bool primero = true;
                foreach (string texto in lista)
                {
                    if (primero)
                    {
                        str.Append("\"" + texto + "\"");
                        primero = false;
                    }
                    else
                        str.Append(", \"" + texto + "\"");
                }
                return str.ToString();
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// Retorna una lista de Strings para 
        /// construir el intellisense del textBox del filtro
        /// </summary>
        /// <param name="listaPersonas"></param>
        /// <returns></returns>
        protected List<string> CreatePopulateDataPersonas(IList<Persona> listaPersonas)
        {
            try
            {
                List<string> response = new List<string>();

                foreach (Persona persona in listaPersonas)
                {
                    if (persona.SegundoNombre != null && persona.SegundoNombre != string.Empty)
                        response.Add(persona.Apellidos + ", " + persona.PrimerNombre + " " + persona.SegundoNombre);
                    else
                        response.Add(persona.Apellidos + ", " + persona.PrimerNombre);
                }

                return response;
            }
            catch (Exception)
            {

                throw;
            }
        }
        
    }

}
